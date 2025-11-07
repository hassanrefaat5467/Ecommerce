using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs
{
    public class OrderProductDto
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
        public ProductDto Product { get; set; }
    }
}
