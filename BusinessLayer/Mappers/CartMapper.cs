using DataAccessLayer.Entities;
using ECommerce.DAL.Entities;
using EcommerceManagement.BLL.DTOs;
using System.Linq;

namespace EcommerceManagement.BLL.Mappers
{
    public static class CartMapper
    {
        public static CartDto ToDto(Cart cart)
        {
            if (cart == null) return null;

            return new CartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Products = cart.Products?.Select(p => ProductMapper.ToDto(p)).ToList()
            };
        }

        public static Cart ToEntity(CartDto dto)
        {
            if (dto == null) return null;

            return new Cart
            {
                Id = dto.Id,
                UserId = dto.UserId,
                Products = dto.Products?.Select(p => ProductMapper.ToEntity(p)).ToList()
            };
        }
    }
}
