using System.ComponentModel.DataAnnotations;

namespace LuxuryCarRental.Models
{
    public static class DriverApplicationStatus
    {
        public const string Pending = "pending";
        public const string Approved = "approved";
        public const string Rejected = "rejected";
    }

    public class DriverApplication
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string VehicleType { get; set; } = string.Empty;

        public int Experience { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = DriverApplicationStatus.Pending;

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}
