using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalAPI.Domain.Entities;
using RentalAPI.Infrastructure.Data;
using RentalAPI.Infrastructure.Messaging;
using RentalAPI.Infrastructure.Services;

namespace RentalAPI.Api.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertiesController(AppDbContext db, IStorageService storage, RabbitMqPublisher mq) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? city,
        [FromQuery] DateTime? checkIn,
        [FromQuery] DateTime? checkOut)
    {
        var q = db.Properties.Where(p => p.IsActive);
        if (!string.IsNullOrEmpty(city))
            q = q.Where(p => EF.Functions.ILike(p.City, $"%{city}%"));

        if (checkIn.HasValue && checkOut.HasValue)
        {
            var ci = checkIn.Value.Date;
            var co = checkOut.Value.Date;
            q = q.Where(p => !p.Reservations.Any(r =>
                r.Status != "Cancelled" &&
                r.CheckIn.Date  < co &&
                r.CheckOut.Date > ci));
        }

        var results = await q.Select(p => new PropertyFlatDto(
            p.Id, p.OwnerId, p.Title, p.Description, p.City, p.Address,
            p.PricePerNight, p.MaxGuests, p.Bedrooms, p.Bathrooms,
            p.IsActive, p.CreatedAt, p.ImageUrl,
            p.Owner.FirstName, p.Owner.LastName, p.Owner.Email
        )).ToListAsync();

        return Ok(results);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await db.Properties
            .Where(x => x.Id == id && x.IsActive)
            .Select(x => new PropertyFlatDto(
                x.Id, x.OwnerId, x.Title, x.Description, x.City, x.Address,
                x.PricePerNight, x.MaxGuests, x.Bedrooms, x.Bathrooms,
                x.IsActive, x.CreatedAt, x.ImageUrl,
                x.Owner.FirstName, x.Owner.LastName, x.Owner.Email))
            .FirstOrDefaultAsync();

        return p is null ? NotFound() : Ok(p);
    }

    // ── GET /api/properties/mine/{id} — para el owner, sin filtro IsActive ──
    [HttpGet("mine/{id:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> GetMine(Guid id)
    {
        var p = await db.Properties
            .Where(x => x.Id == id && x.OwnerId == UserId)
            .Select(x => new PropertyFlatDto(
                x.Id, x.OwnerId, x.Title, x.Description, x.City, x.Address,
                x.PricePerNight, x.MaxGuests, x.Bedrooms, x.Bathrooms,
                x.IsActive, x.CreatedAt, x.ImageUrl,
                x.Owner.FirstName, x.Owner.LastName, x.Owner.Email))
            .FirstOrDefaultAsync();
        return p is null ? NotFound() : Ok(p);
    }

    [HttpGet("owner/{ownerId:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> GetByOwner(Guid ownerId)
    {
        var list = await db.Properties
            .Where(p => p.OwnerId == ownerId)
            .Select(p => new PropertyFlatDto(
                p.Id, p.OwnerId, p.Title, p.Description, p.City, p.Address,
                p.PricePerNight, p.MaxGuests, p.Bedrooms, p.Bathrooms,
                p.IsActive, p.CreatedAt, p.ImageUrl,
                p.Owner.FirstName, p.Owner.LastName, p.Owner.Email))
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost, Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Create([FromForm] CreatePropertyRequest req)
    {
        string? imageUrl = null;
        if (req.Image is { Length: > 0 })
        {
            await using var stream = req.Image.OpenReadStream();
            imageUrl = await storage.UploadAsync(stream, req.Image.FileName, req.Image.ContentType);
        }

        var property = new Property
        {
            OwnerId       = UserId,
            Title         = req.Title,
            Description   = req.Description,
            City          = req.City,
            Address       = req.Address,
            PricePerNight = req.PricePerNight,
            MaxGuests     = req.MaxGuests,
            Bedrooms      = req.Bedrooms,
            Bathrooms     = req.Bathrooms,
            ImageUrl      = imageUrl
        };
        db.Properties.Add(property);
        await db.SaveChangesAsync();

        var owner = await db.Users.FindAsync(UserId);
        return CreatedAtAction(nameof(Get), new { id = property.Id },
            new PropertyFlatDto(property.Id, property.OwnerId, property.Title, property.Description,
                property.City, property.Address, property.PricePerNight, property.MaxGuests,
                property.Bedrooms, property.Bathrooms, property.IsActive, property.CreatedAt,
                property.ImageUrl, owner?.FirstName ?? "", owner?.LastName ?? "", owner?.Email ?? ""));
    }

    [HttpPut("{id:guid}"), Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromForm] UpdatePropertyRequest req)
    {
        var p = await db.Properties
            .Include(x => x.Owner)
            .FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == UserId);
        if (p is null) return NotFound();

        if (req.Image is { Length: > 0 })
        {
            await using var stream = req.Image.OpenReadStream();
            p.ImageUrl = await storage.UploadAsync(stream, req.Image.FileName, req.Image.ContentType);
        }

        p.Title         = req.Title;
        p.Description   = req.Description;
        p.City          = req.City;
        p.Address       = req.Address;
        p.PricePerNight = req.PricePerNight;
        p.MaxGuests     = req.MaxGuests;
        p.Bedrooms      = req.Bedrooms;
        p.Bathrooms     = req.Bathrooms;

        await db.SaveChangesAsync();
        return Ok(new PropertyFlatDto(p.Id, p.OwnerId, p.Title, p.Description, p.City, p.Address,
            p.PricePerNight, p.MaxGuests, p.Bedrooms, p.Bathrooms, p.IsActive, p.CreatedAt,
            p.ImageUrl, p.Owner.FirstName, p.Owner.LastName, p.Owner.Email));
    }

    // ── DELETE: soft-delete + cancelar reservas + notificar clientes ─────────
    [HttpDelete("{id:guid}"), Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var p = await db.Properties
            .Include(x => x.Owner)
            .Include(x => x.Reservations).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == UserId);
        if (p is null) return NotFound();

        var activeReservations = p.Reservations
            .Where(r => r.Status is "Confirmed" or "Pending")
            .ToList();

        // ✅ Cancelar reservas activas y notificar a cada cliente
        foreach (var reservation in activeReservations)
        {
            reservation.Status = "Cancelled";

            // Email al cliente
            await mq.PublishAsync("notifications", new
            {
                UserId  = reservation.UserId,
                Type    = "Email",
                Subject = $"Tu reserva fue cancelada: {p.Title}",
                Body    = EmailTemplates.ReservationCancelledByOwner(
                            reservation.User.FirstName, p.Title, p.City,
                            reservation.CheckIn, reservation.CheckOut,
                            p.Owner.FirstName),
                ToEmail = reservation.User.Email,
                ToName  = $"{reservation.User.FirstName} {reservation.User.LastName}"
            });
        }

        p.IsActive = false;
        await db.SaveChangesAsync();

        return Ok(new { HasActiveReservations = activeReservations.Count > 0, Count = activeReservations.Count });
    }
}

// ✅ DTO plano sin referencias circulares
public record PropertyFlatDto(
    Guid Id, Guid OwnerId, string Title, string Description,
    string City, string Address, decimal PricePerNight,
    int MaxGuests, int Bedrooms, int Bathrooms,
    bool IsActive, DateTime CreatedAt, string? ImageUrl,
    string OwnerFirstName, string OwnerLastName, string OwnerEmail);

public record CreatePropertyRequest(
    string Title, string Description, string City, string Address,
    decimal PricePerNight, int MaxGuests, int Bedrooms, int Bathrooms,
    IFormFile? Image = null);

public record UpdatePropertyRequest(
    string Title, string Description, string City, string Address,
    decimal PricePerNight, int MaxGuests, int Bedrooms, int Bathrooms,
    IFormFile? Image = null);
