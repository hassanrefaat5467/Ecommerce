using BusinessLayer.DTOs;
using EcommerceManagement.BLL.DTOs;

namespace BusinessLayer.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(string userId);
        Task<OrderDto?> GetByIdAsync(int id);
        Task AddAsync(OrderDto orderDto);
        Task UpdateAsync(OrderDto orderDto);
        Task DeleteAsync(int id);
        Task<int> CreateFromCartAsync(string userId, List<CartProductDto> cartProducts);
        void UpdateOrderStatus(int orderId, string v);
        Task UpdateOrderStatusAsync(int orderId, string v);
    }
}
