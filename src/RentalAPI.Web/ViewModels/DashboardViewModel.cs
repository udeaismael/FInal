using RentalAPI.Web.Models;

namespace RentalAPI.Web.ViewModels;

public class DashboardViewModel
{
    public int TotalProperties { get; set; }
    public int ActiveProperties { get; set; }
    public decimal AveragePricePerNight { get; set; }
    public int TotalReservations { get; set; }
    public int ConfirmedReservations { get; set; }
    public int CancelledReservations { get; set; }
    public decimal TotalIncome { get; set; }
    public double OccupancyRate { get; set; }
    public bool HasLimitedData { get; set; } = false;

    public List<string> PropertyLabels { get; set; } = [];
    public List<decimal> PropertyPrices { get; set; } = [];
    public Dictionary<string, int> PropertiesByCity { get; set; } = [];
    public List<ReservationDto> RecentReservations { get; set; } = [];
}
