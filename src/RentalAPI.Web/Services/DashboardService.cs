using RentalAPI.Web.ViewModels;

namespace RentalAPI.Web.Services;

public class DashboardService(IPropertyService properties, IReservationService reservations) : IDashboardService
{
    public async Task<DashboardViewModel> GetOwnerDashboardAsync(Guid ownerId)
    {
        var propertiesTask   = properties.GetMyPropertiesAsync(ownerId);
        var reservationsTask = reservations.GetOwnerReservationsAsync();
        await Task.WhenAll(propertiesTask, reservationsTask);

        var myProperties   = propertiesTask.Result;
        var myReservations = reservationsTask.Result;

        var confirmed = myReservations.Where(r => r.Status == "Confirmed").ToList();
        var cancelled = myReservations.Where(r => r.Status == "Cancelled").ToList();
        var totalIncome = confirmed.Sum(r => r.TotalPrice);

        // ✅ Ocupación: usar comparación DateTime correcta (sin Math.Min/Max)
        var today  = DateTime.UtcNow.Date;
        var from30 = today.AddDays(-30);

        int bookedNights = 0;
        foreach (var r in confirmed.Where(r => r.CheckOut.Date >= from30 && r.CheckIn.Date <= today))
        {
            var start = r.CheckIn.Date  > from30           ? r.CheckIn.Date  : from30;
            var end   = r.CheckOut.Date < today.AddDays(1) ? r.CheckOut.Date : today.AddDays(1);
            var days  = (end - start).Days;
            if (days > 0) bookedNights += days;
        }

        var totalAvailableNights = myProperties.Count(p => p.IsActive) * 30;
        var occupancy = totalAvailableNights > 0 ? (double)bookedNights / totalAvailableNights * 100 : 0;

        return new DashboardViewModel
        {
            TotalProperties       = myProperties.Count,
            ActiveProperties      = myProperties.Count(p => p.IsActive),
            AveragePricePerNight  = myProperties.Count > 0 ? myProperties.Average(p => p.PricePerNight) : 0,
            TotalReservations     = myReservations.Count,
            ConfirmedReservations = confirmed.Count,
            CancelledReservations = cancelled.Count,
            TotalIncome           = totalIncome,
            OccupancyRate         = Math.Round(occupancy, 1),
            HasLimitedData        = false,
            PropertyLabels        = myProperties.Select(p => p.Title.Length > 20 ? p.Title[..17] + "..." : p.Title).ToList(),
            PropertyPrices        = myProperties.Select(p => p.PricePerNight).ToList(),
            PropertiesByCity      = myProperties.GroupBy(p => p.City).ToDictionary(g => g.Key, g => g.Count()),
            RecentReservations    = myReservations.Take(5).ToList()
        };
    }
}
