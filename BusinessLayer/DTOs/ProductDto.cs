using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public string? Image { get; set; }

        public string? Photo { get; set; }

        // File uploaded from Create view
        [Display(Name = "Product Image")]
        public IFormFile? ImageFile { get; set; }
        public string? CategoryName { get; set; }
        public int Quantity { get; set; }

    }
}
