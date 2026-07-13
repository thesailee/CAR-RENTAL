using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LuxuryCarRental.Models
{
    public static class BookingStatus
    {
        public const string Pending = "pending";
        public const string Confirmed = "confirmed";
        public const string InProgress = "in_progress";
        public const string Completed = "completed";
        public const string Cancelled = "cancelled";
    }

    public static class InsuranceOption
    {
        public const string Basic = "basic";
        public const string Premium = "premium";
        public const string Zero = "zero";
    }

    public static class PaymentMethodOption
    {
        public const string Cash = "cash";
        public const string BankTransfer = "bank_transfer";
        public const string VnPay = "vnpay";
        public const string Momo = "momo";
        public const string Stripe = "stripe";
        public const string Installment = "installment";
    }

    public static class PaymentStatusOption
    {
        public const string Unpaid = "unpaid";
        public const string Paid = "paid";
        public const string Refunded = "refunded";
    }

    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int VehicleId { get; set; }
        [ForeignKey(nameof(VehicleId))]
        public Vehicle? Vehicle { get; set; }

        // Nullable: allows guest checkout, mirrors the React app which does not require login to book
        public int? UserAccountId { get; set; }
        [ForeignKey(nameof(UserAccountId))]
        public UserAccount? UserAccount { get; set; }

        [Required, StringLength(150)]
        public string VehicleName { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string PickUpLocation { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string DropOffLocation { get; set; } = string.Empty;

        public DateTime PickUpDate { get; set; }
        [StringLength(10)]
        public string PickUpTime { get; set; } = "09:00";

        public DateTime DropOffDate { get; set; }
        [StringLength(10)]
        public string DropOffTime { get; set; } = "09:00";

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OriginalPrice { get; set; }

        public int Days { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = BookingStatus.Pending;

        [Required, StringLength(150)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string InsuranceType { get; set; } = InsuranceOption.Basic;

        [Column(TypeName = "decimal(18,2)")]
        public decimal InsurancePrice { get; set; }

        public int LoyaltyPointsEarned { get; set; }

        public bool HasChauffeur { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChauffeurPrice { get; set; }

        [StringLength(50)]
        public string? FlightNumber { get; set; }

        [StringLength(100)]
        public string? WeddingTheme { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required, StringLength(20)]
        public string PaymentMethod { get; set; } = PaymentMethodOption.Cash;

        [Required, StringLength(20)]
        public string PaymentStatus { get; set; } = PaymentStatusOption.Unpaid;

        public int? PromoCodeId { get; set; }
        [ForeignKey(nameof(PromoCodeId))]
        public PromoCode? PromoCode { get; set; }

        [StringLength(30)]
        public string? PromoApplied { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CancellationFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? RefundAmount { get; set; }
    }
}
