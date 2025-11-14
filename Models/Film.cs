using System.ComponentModel.DataAnnotations;

namespace Films_project.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Url]
        public string? ImageUrl { get; set; }

        [Range(0, 1000)]
        public decimal Price { get; set; }
    }
}