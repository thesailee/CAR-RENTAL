using System.ComponentModel.DataAnnotations;

namespace LuxuryCarRental.Models
{
    public static class UserRole
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }

    public static class LicenseStatus
    {
        public const string None = "none";
        public const string Pending = "pending";
        public const string Approved = "approved";
        public const string Rejected = "rejected";
    }

    // NOTE (student project requirement): passwords are stored in PLAIN TEXT on purpose.
    // This is intentionally insecure and is ONLY acceptable for a classroom / learning exercise.
    // In any real-world project, use ASP.NET Core Identity or a proper password hasher (e.g. BCrypt).
    public class UserAccount
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Password { get; set; } = string.Empty; // plain text, per project requirements

        [StringLength(30)]
        public string? Phone { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; } = UserRole.Customer;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Avatar { get; set; }

        [StringLength(500)]
        public string? LicenseImageFront { get; set; }

        [StringLength(500)]
        public string? LicenseImageBack { get; set; }

        [Required, StringLength(20)]
        public string LicenseStatusValue { get; set; } = LicenseStatus.None;

        public int LoyaltyPoints { get; set; }

        public bool IsVip { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<WishlistItem> Wishlist { get; set; } = new List<WishlistItem>();
    }

    // Join entity for the many-to-many "wishlist" relationship between UserAccount and Vehicle
    public class WishlistItem
    {
        public int UserAccountId { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(UserAccountId))]
        public UserAccount? UserAccount { get; set; }

        public int VehicleId { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(VehicleId))]
        public Vehicle? Vehicle { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
