using BusinessLayer.DTOs;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcommerceManagement.BLL.DTOs
{
    public class CartDto
    {    
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        // M:M relationship → products in cart
        public ICollection<ProductDto>? Products { get; set; }
    }
}
