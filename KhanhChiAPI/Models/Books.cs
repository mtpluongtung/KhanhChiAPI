// Models/Book.cs
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [MaxLength(50)]
        public string Author { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be >= 0")]
        public decimal Price { get; set; }

        [Required]
        [Range(1900, 2100, ErrorMessage = "PublishedYear must be between 1900 and 2100")]
        public int PublishedYear { get; set; }
    }
}
