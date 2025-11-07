using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs
{
    public class CartProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        [Required]
        public int Quantity { get; set; } = 1;
        public string ImageUrl { get; set; }
    }
}
