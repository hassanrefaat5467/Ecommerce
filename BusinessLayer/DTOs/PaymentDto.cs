using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs
{
    public class PaymentDto
    {
        public int Id { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive.")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Completed";

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "Stripe";

        [Required]
        public int OrderId { get; set; }
    }
}
