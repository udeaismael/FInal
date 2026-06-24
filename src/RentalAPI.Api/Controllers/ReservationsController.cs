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
[Route("api/reservations")]
[Authorize]
public class ReservationsController(AppDbContext db, RabbitMqPublisher mq) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Create(CreateReservationRequest req)
    {
        var kyc = await db.KycValidations.FirstOrDefaultAsync(k => k.UserId == UserId);
        if (kyc is null || kyc.Status != "Approved")
            return BadRequest("KYC validation required before making reservations.");

        if (req.CheckIn.Date >= req.CheckOut.Date)
            return BadRequest("CheckOut must be after CheckIn.");

        var checkIn  = DateTime.SpecifyKind(req.CheckIn.Date.AddHours(14), DateTimeKind.Utc);
        var checkOut = DateTime.SpecifyKind(req.CheckOut.Date.AddHours(12), DateTimeKind.Utc);

        var overlap = await db.Reservations.AnyAsync(r =>
            r.PropertyId == req.PropertyId &&
            r.Status != "Cancelled" &&
            r.CheckIn < checkOut &&
            r.CheckOut > checkIn);

        if (overlap) return Conflict("Property is not available for the selected dates.");

        var property = await db.Properties
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == req.PropertyId && p.IsActive);

        if (property is null) return NotFound("Property not found.");

        var client = await db.Users.FindAsync(UserId);
        if (client is null) return NotFound("User not found.");

        var nights     = (checkOut.Date - checkIn.Date).Days;
        var totalPrice = property.PricePerNight * nights;

        var reservation = new Reservation
        {
            UserId      = UserId,
            PropertyId  = req.PropertyId,
            CheckIn     = checkIn,
            CheckOut    = checkOut,
            TotalPrice  = totalPrice,
            Status      = "Confirmed",
            CreatedAt   = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc)
        };

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        // Email al cliente
        await mq.PublishAsync("notifications", new
        {
            UserId  = client.Id,
            Type    = "Email",
            Subject = $"Reserva confirmada: {property.Title}",
            Body    = EmailTemplates.ReservationConfirmedClient(
                        client.FirstName, property.Title, property.City,
                        checkIn, checkOut, totalPrice),
            ToEmail = client.Email,
            ToName  = $"{client.FirstName} {client.LastName}"
        });

        // Email al owner
        await mq.PublishAsync("notifications", new
        {
            UserId  = property.OwnerId,
            Type    = "Email",
            Subject = $"Nueva reserva en: {property.Title}",
            Body    = EmailTemplates.ReservationNotifyOwner(
                        property.Owner.FirstName,
                        $"{client.FirstName} {client.LastName}",
                        client.Email,
                        property.Title, checkIn, checkOut, totalPrice),
            ToEmail = property.Owner.Email,
            ToName  = $"{property.Owner.FirstName} {property.Owner.LastName}"
        });

        // ✅ DTO plano sin referencias circulares
        return CreatedAtAction(nameof(Get), new { id = reservation.Id }, ToDto(reservation, property.Title, property.City, property.ImageUrl));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var reservation = await db.Reservations
            .Include(r => r.Property).ThenInclude(p => p.Owner)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == UserId);

        if (reservation is null) return NotFound();
        if (reservation.Status == "Cancelled") return BadRequest("Reservation already cancelled.");

        reservation.Status = "Cancelled";
        await db.SaveChangesAsync();

        await mq.PublishAsync("notifications", new
        {
            UserId  = reservation.UserId,
            Type    = "Email",
            Subject = $"Reserva cancelada: {reservation.Property.Title}",
            Body    = EmailTemplates.ReservationCancelledClient(
                        reservation.User.FirstName,
                        reservation.Property.Title,
                        reservation.CheckIn),
            ToEmail = reservation.User.Email,
            ToName  = $"{reservation.User.FirstName} {reservation.User.LastName}"
        });

        await mq.PublishAsync("notifications", new
        {
            UserId  = reservation.Property.OwnerId,
            Type    = "Email",
            Subject = $"Reserva cancelada en: {reservation.Property.Title}",
            Body    = EmailTemplates.ReservationCancelledOwner(
                        reservation.Property.Owner.FirstName,
                        $"{reservation.User.FirstName} {reservation.User.LastName}",
                        reservation.Property.Title,
                        reservation.CheckIn),
            ToEmail = reservation.Property.Owner.Email,
            ToName  = $"{reservation.Property.Owner.FirstName} {reservation.Property.Owner.LastName}"
        });

        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var r = await db.Reservations
            .Where(x => x.Id == id && x.UserId == UserId)
            .Select(x => new ReservationFlatDto(
                x.Id, x.UserId, x.PropertyId, x.CheckIn, x.CheckOut,
                x.TotalPrice, x.Status, x.CreatedAt,
                x.Property.Title, x.Property.City, x.Property.ImageUrl))
            .FirstOrDefaultAsync();
        return r is null ? NotFound() : Ok(r);
    }

    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var list = await db.Reservations
            .Where(r => r.UserId == UserId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReservationFlatDto(
                r.Id, r.UserId, r.PropertyId, r.CheckIn, r.CheckOut,
                r.TotalPrice, r.Status, r.CreatedAt,
                r.Property.Title, r.Property.City, r.Property.ImageUrl))
            .ToListAsync();
        return Ok(list);
    }

    // ── Endpoint para dashboard del owner ────────────────────────────────────
    [HttpGet("owner")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> GetOwnerReservations()
    {
        var list = await db.Reservations
            .Where(r => r.Property.OwnerId == UserId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReservationFlatDto(
                r.Id, r.UserId, r.PropertyId, r.CheckIn, r.CheckOut,
                r.TotalPrice, r.Status, r.CreatedAt,
                r.Property.Title, r.Property.City, r.Property.ImageUrl))
            .ToListAsync();
        return Ok(list);
    }

    private static ReservationFlatDto ToDto(Reservation r, string title, string city, string? img)
        => new(r.Id, r.UserId, r.PropertyId, r.CheckIn, r.CheckOut,
               r.TotalPrice, r.Status, r.CreatedAt, title, city, img);
}

public record CreateReservationRequest(Guid PropertyId, DateTime CheckIn, DateTime CheckOut);

// ✅ DTO plano: sin propiedades de navegación → evita ciclos de serialización
public record ReservationFlatDto(
    Guid Id, Guid UserId, Guid PropertyId,
    DateTime CheckIn, DateTime CheckOut,
    decimal TotalPrice, string Status, DateTime CreatedAt,
    string PropertyTitle, string PropertyCity, string? PropertyImageUrl);
