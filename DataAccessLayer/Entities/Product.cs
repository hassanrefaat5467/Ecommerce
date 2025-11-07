using EcommerceManagement.DAL.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.DAL.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }

        // New: store photo reference (URL or relative path)
        public string? Photo { get; set; }

        // ✅ NEW: Track who created this product (for buyer ownership)
        public string? CreatedByUserId { get; set; }
        
        // ✅ NEW: Track creation date
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // FK
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Relations
        public ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
        public ICollection<Cart> Carts { get; set; } = new HashSet<Cart>();
    }
}



