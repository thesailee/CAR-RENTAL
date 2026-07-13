using LuxuryCarRental.Models;

namespace LuxuryCarRental.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalVehicles { get; set; }
        public int AvailableVehicles { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalCustomers { get; set; }
        public int PendingDriverApplications { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
    }

    public class VehicleFormViewModel
    {
        public Vehicle Vehicle { get; set; } = new();
        public List<string> Categories { get; set; } = new()
        {
            VehicleCategory.LuxurySedan, VehicleCategory.PremiumSUV, VehicleCategory.SportsCar,
            VehicleCategory.ElectricHybrid, VehicleCategory.Economy
        };
        public string FeaturesText { get; set; } = string.Empty; // one feature per line, mapped to Vehicle.Features
    }

    public class PromoCodeFormViewModel
    {
        public PromoCode PromoCode { get; set; } = new();
    }

    public class BlogPostFormViewModel
    {
        public BlogPost BlogPost { get; set; } = new();
    }
}
