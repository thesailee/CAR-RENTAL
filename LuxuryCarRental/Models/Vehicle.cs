using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LuxuryCarRental.Models
{
    public static class VehicleCategory
    {
        public const string LuxurySedan = "Luxury Sedan";
        public const string PremiumSUV = "Premium SUV";
        public const string SportsCar = "Sports Car";
        public const string ElectricHybrid = "Electric Hybrid";
        public const string Economy = "Economy";
    }

    public static class VehicleStatus
    {
        public const string Available = "Available";
        public const string Booked = "Booked";
        public const string Maintenance = "Maintenance";
    }

    public class Vehicle
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Category { get; set; } = VehicleCategory.LuxurySedan;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerDay { get; set; }

        [Required, StringLength(20)]
        public string Transmission { get; set; } = "Automatic";

        [Required, StringLength(20)]
        public string FuelType { get; set; } = "Gasoline";

        public int Seats { get; set; }

        [Required, StringLength(500)]
        public string Image { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? GalleryImages { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = VehicleStatus.Available;

        public bool Available { get; set; } = true;

        [StringLength(200)]
        public string Engine { get; set; } = string.Empty;

        [StringLength(100)]
        public string Acceleration { get; set; } = string.Empty;

        [StringLength(100)]
        public string TopSpeed { get; set; } = string.Empty;

        [StringLength(100)]
        public string Horsepower { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Features { get; set; }

        public DateTime? InsuranceExpiry { get; set; }
        public DateTime? RegistrationExpiry { get; set; }

        public ICollection<MaintenanceLog> MaintenanceLogs { get; set; } = new List<MaintenanceLog>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<WishlistItem> WishlistedBy { get; set; } = new List<WishlistItem>();

        [NotMapped]
        public List<string> FeatureList
        {
            get => string.IsNullOrWhiteSpace(Features) ? new List<string>() : Features.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList();
            set => Features = string.Join('|', value);
        }

        [NotMapped]
        public List<string> GalleryList
        {
            get => string.IsNullOrWhiteSpace(GalleryImages) ? new List<string>() : GalleryImages.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList();
            set => GalleryImages = string.Join('|', value);
        }
    }
}
