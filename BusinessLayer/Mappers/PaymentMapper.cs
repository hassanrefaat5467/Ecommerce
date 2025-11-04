using BusinessLayer.DTOs;
using ECommerce.DAL.Entities;
using EcommerceManagement.BLL.DTOs;
using EcommerceManagement.DAL.Entities;

namespace EcommerceManagement.BLL.Mappers
{
    public static class PaymentMapper
    {
        public static PaymentDto ToDto(Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentStatus = payment.PaymentStatus,
                PaymentMethod = payment.PaymentMethod,
                OrderId = payment.OrderId
            };
        }

        public static Payment ToEntity(PaymentDto dto)
        {
            return new Payment
            {
                Id = dto.Id,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentStatus = dto.PaymentStatus,
                PaymentMethod = dto.PaymentMethod,
                OrderId = dto.OrderId
            };
        }
    }
}
