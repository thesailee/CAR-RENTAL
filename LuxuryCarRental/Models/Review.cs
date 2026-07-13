using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LuxuryCarRental.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int VehicleId { get; set; }
        [ForeignKey(nameof(VehicleId))]
        public Vehicle? Vehicle { get; set; }

        public int? UserAccountId { get; set; }
        [ForeignKey(nameof(UserAccountId))]
        public UserAccount? UserAccount { get; set; }

        [Required, StringLength(150)]
        public string CustomerName { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required, StringLength(2000)]
        public string Comment { get; set; } = string.Empty;

        // '|' delimited list of image URLs, kept simple for a student project
        [StringLength(2000)]
        public string? Images { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [StringLength(1000)]
        public string? OwnerReply { get; set; }

        [NotMapped]
        public List<string> ImageList
        {
            get => string.IsNullOrWhiteSpace(Images) ? new List<string>() : Images.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList();
            set => Images = string.Join('|', value);
        }
    }
}
