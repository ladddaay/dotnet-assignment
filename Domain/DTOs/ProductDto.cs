using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs
{
    public class ProductDto
    {
        [Required]
        public string Name { get; set;  } = null!;
        [Required]
        public int Price { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public string Category { get; set; } = null!;
    }
}
