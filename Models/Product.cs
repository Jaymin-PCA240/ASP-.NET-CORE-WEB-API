using System.ComponentModel.DataAnnotations; 

namespace MyWebApi.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MaxLength(80, ErrorMessage = "Name max length is 80 characters")]
        public string Name { get; set; } = null!;
        [MaxLength(200)]
        public string? Description { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
