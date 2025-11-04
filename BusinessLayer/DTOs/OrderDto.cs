using BusinessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcommerceManagement.BLL.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }

        [Required]
        public string UserId { get; set; }

        // Payment Info (1:1)
        public PaymentDto? Payment { get; set; }
        public string? Status { get; set; }

        // M:M Products with quantity info
        public ICollection<OrderProductDto>? Products { get; set; }
    }
}
