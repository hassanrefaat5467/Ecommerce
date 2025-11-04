using ECommerce.DAL.Entities;

namespace EcommerceManagement.DAL.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }

        // Only OrderId - NO UserId
        public int OrderId { get; set; }
        public Order Order { get; set; }
    }
}