using System.ComponentModel.DataAnnotations;

namespace LuxuryCarRental.Models
{
    public class Testimonial
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Role { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Avatar { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required, StringLength(1000)]
        public string Text { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string VehicleModel { get; set; } = string.Empty;
    }
}
