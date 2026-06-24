namespace RentalAPI.Web.Models;

// ── Auth ──────────────────────────────────────────────────────────────────
public record RegisterRequestDto(string Email, string Password, string FirstName, string LastName, string? Role);
public record LoginRequestDto(string Email, string Password);
public record TokenResponseDto(string AccessToken, string RefreshToken);

// ── Properties ────────────────────────────────────────────────────────────
// Coincide con PropertyFlatDto de la API (campos planos sin navegación)
public class PropertyDto
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string City { get; set; } = "";
    public string Address { get; set; } = "";
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ImageUrl { get; set; }
    // Campos planos del owner (en lugar de objeto anidado)
    public string OwnerFirstName { get; set; } = "";
    public string OwnerLastName { get; set; } = "";
    public string OwnerEmail { get; set; } = "";

    // Helper para las vistas que usan Model.Owner?.FirstName
    public OwnerInfoDto? Owner => new()
    {
        FirstName = OwnerFirstName,
        LastName  = OwnerLastName,
        Email     = OwnerEmail
    };
}

public class OwnerInfoDto
{
    public Guid OwnerId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
}

// Coincide con el resultado de Search (subset de PropertyFlatDto)
public class PropertySearchItemDto
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = "";
    public string City { get; set; } = "";
    public decimal PricePerNight { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int MaxGuests { get; set; }
    public string? ImageUrl { get; set; }
}

public record CreatePropertyRequestDto(
    string Title, string Description, string City, string Address,
    decimal PricePerNight, int MaxGuests, int Bedrooms, int Bathrooms);

// ── Reservations ──────────────────────────────────────────────────────────
// Coincide con ReservationFlatDto de la API
public class ReservationDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PropertyId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string PropertyTitle { get; set; } = "";
    public string PropertyCity { get; set; } = "";
    public string? PropertyImageUrl { get; set; }
}

public record CreateReservationRequestDto(Guid PropertyId, DateTime CheckIn, DateTime CheckOut);

// ── Wishlist ──────────────────────────────────────────────────────────────
public class WishlistItemDto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public string Title { get; set; } = "";
    public string City { get; set; } = "";
    public decimal PricePerNight { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── KYC ───────────────────────────────────────────────────────────────────
public record KycUploadResponseDto(Guid Id, string Status, string Message);
public class KycStatusDto
{
    public string Status { get; set; } = "Pending";
    public DateTime? ProcessedAt { get; set; }
    public string? RejectionReason { get; set; }
}

// ── Delete Result ─────────────────────────────────────────────────────────
public class DeletePropertyResultDto
{
    public bool HasActiveReservations { get; set; }
    public int Count { get; set; }
}

// ── Dashboard ─────────────────────────────────────────────────────────────
public class OwnerDashboardDto
{
    public int TotalReservations { get; set; }
    public decimal TotalIncome { get; set; }
    public int ConfirmedReservations { get; set; }
    public int CancelledReservations { get; set; }
    public List<ReservationDto> RecentReservations { get; set; } = [];
}
