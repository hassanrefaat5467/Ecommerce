using BusinessLayer.DTOs;
using DataAccessLayer.Entities;
using ECommerce.DAL.Entities;
using EcommerceManagement.BLL.DTOs;
using EcommerceManagement.DAL.Entities;
using System.Linq;

namespace EcommerceManagement.BLL.Mappers
{
    public static class OrderMapper
    {
        public static OrderDto ToDto(Order order)
        {
            if (order == null) return null;

            return new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalPrice = order.TotalPrice,
                UserId = order.UserId,
                Payment = order.Payment != null ? PaymentMapper.ToDto(order.Payment) : null,
                Status=order.Status,
                // ✅ Map through OrderProducts (with Quantity and Product details)
                Products = order.OrderProducts?.Select(op => new OrderProductDto
                {
                    OrderId = op.OrderId,
                    ProductId = op.ProductId,
                    Quantity = op.Quantity,
                   
                    Product = ProductMapper.ToDto(op.Product)
                }).ToList()
            };
        }

        public static Order ToEntity(OrderDto dto)
        {
            if (dto == null) return null;

            return new Order
            {
                Id = dto.Id,
                OrderDate = dto.OrderDate,
                TotalPrice = dto.TotalPrice,
                UserId = dto.UserId,
                Status=dto.Status,
                Payment = dto.Payment != null ? PaymentMapper.ToEntity(dto.Payment) : null,

                OrderProducts = dto.Products?.Select(op => new OrderProduct
                {
                    ProductId = op.ProductId,
                    Quantity = op.Quantity
                }).ToList()
            };
        }
    }
}
