using BusinessLayer.Interfaces;
using DataAccessLayer.Repositories.Interfaces;

using EcommerceManagement.BLL.DTOs;
using EcommerceManagement.BLL.Mappers;

namespace ECommerce.BLL.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<CartDto?> GetByUserIdAsync(int userId)
        {
            var cart = await _cartRepo.GetByIdAsync(userId);
            return cart == null ? null : CartMapper.ToDto(cart);
        }

        public async Task AddProductAsync(int userId, int productId)
        {
            var cart = await _cartRepo.GetByIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found");

            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                throw new Exception("Product not found");

            cart.Products.Add(product);
            await _cartRepo.UpdateAsync(cart);
        }

        public async Task RemoveProductAsync(int userId, int productId)
        {
            var cart = await _cartRepo.GetByIdAsync(userId);
            if (cart == null)
                throw new Exception("Cart not found");

            var product = cart.Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                cart.Products.Remove(product);
                await _cartRepo.UpdateAsync(cart);
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await _cartRepo.GetByIdAsync(userId);
            if (cart != null)
            {
                cart.Products.Clear();
                await _cartRepo.UpdateAsync(cart);
            }
        }
    }
}
