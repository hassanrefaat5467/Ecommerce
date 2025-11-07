using EcommerceManagement.BLL.DTOs;

namespace BusinessLayer.Interfaces
{
    public interface ICartService
    {
        Task<CartDto?> GetByUserIdAsync(int userId);
        Task AddProductAsync(int userId, int productId);
        Task RemoveProductAsync(int userId, int productId);
        Task ClearCartAsync(int userId);
    }
}
