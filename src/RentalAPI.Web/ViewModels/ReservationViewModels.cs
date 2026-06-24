using System.ComponentModel.DataAnnotations;
using RentalAPI.Web.Models;

namespace RentalAPI.Web.ViewModels;

public class MyReservationsViewModel
{
    public List<ReservationDto> Reservations { get; set; } = [];
}

public class CreateReservationViewModel
{
    public Guid PropertyId { get; set; }
    public string PropertyTitle { get; set; } = "";
    public decimal PricePerNight { get; set; }

    [Required, Display(Name = "Check-in")]
    [DataType(DataType.Date)]
    public DateTime CheckIn { get; set; } = DateTime.Today.AddDays(1);

    [Required, Display(Name = "Check-out")]
    [DataType(DataType.Date)]
    public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(2);
}
