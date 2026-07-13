using LuxuryCarRental.Models;

namespace LuxuryCarRental.ViewModels
{
    public class FleetListViewModel
    {
        public List<Vehicle> Vehicles { get; set; } = new();
        public string? SelectedCategory { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool AvailableOnly { get; set; }
        public List<string> Categories { get; set; } = new()
        {
            VehicleCategory.LuxurySedan, VehicleCategory.PremiumSUV, VehicleCategory.SportsCar,
            VehicleCategory.ElectricHybrid, VehicleCategory.Economy
        };
    }

    public class VehicleDetailsViewModel
    {
        public Vehicle Vehicle { get; set; } = null!;
        public List<Review> Reviews { get; set; } = new();
        public double AverageRating => Reviews.Count == 0 ? 0 : Reviews.Average(r => r.Rating);
        public bool IsWishlisted { get; set; }
    }
}
