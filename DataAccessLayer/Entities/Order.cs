using DataAccessLayer.Entities;
using ECommerce.DAL.Entities;

namespace EcommerceManagement.DAL.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }

        // 🔗 FK to ApplicationUser (user who made the order)
        public string? UserId { get; set; }
        public ApplicationUser ? User { get; set; }

        // 🔗 One-to-one with Payment (optional)
        public int? PaymentId { get; set; }
        public Payment Payment { get; set; }
        public bool IsPaid { get; set; } = false;
        public string Status { get; set; } = "Pending";
        public DateTime? PaymentDate { get; set; }



        // 🔗 Many-to-many via OrderProduct
        public ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
    }
}
