using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LuxuryCarRental.Models
{
    public static class DiscountTypeOption
    {
        public const string Percentage = "percentage";
        public const string Fixed = "fixed";
    }

    public class PromoCode
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string DiscountType { get; set; } = DiscountTypeOption.Percentage;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int MaxUses { get; set; }

        public int UsedCount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinOrderAmount { get; set; }

        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        public bool IsFlashSale { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
