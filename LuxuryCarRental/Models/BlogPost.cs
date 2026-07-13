using System.ComponentModel.DataAnnotations;

namespace LuxuryCarRental.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required, StringLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Summary { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Image { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Required, StringLength(150)]
        public string Author { get; set; } = string.Empty;
    }
}
