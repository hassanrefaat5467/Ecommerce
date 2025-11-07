using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using DataAccessLayer.Repositories.Implementations;
using DataAccessLayer.Repositories.Interfaces;
using ECommerce.DAL.Entities;
using EcommerceManagement.BLL.DTOs;
using EcommerceManagement.BLL.Mappers;
using EcommerceManagement.DAL.Entities;

namespace ECommerce.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;
     



        public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        // ✅ Get all orders (for admin)
        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepo.GetAllAsync();
            return orders.Select(OrderMapper.ToDto);
        }

        // ✅ NEW: Get orders by user ID
        public async Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(string userId)
        {
            var orders = await _orderRepo.GetByUserIdAsync(userId);
            return orders.Select(OrderMapper.ToDto);
        }

        public void UpdateOrderStatus(int orderId, string newStatus)
        {
            var order = _orderRepo.GetByIdAsync(orderId).Result;
            if (order != null)
            {
                order.Status = newStatus;
                _orderRepo.UpdateAsync(order);
            }
        }

        // ✅ Get specific order by ID
        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            return order == null ? null : OrderMapper.ToDto(order);
        }

        // ✅ Normal order creation (if used by admin)
        public async Task AddAsync(OrderDto orderDto)
        {
            if (orderDto.Products == null || !orderDto.Products.Any())
                throw new ArgumentException("Order must contain at least one product");

            var entity = OrderMapper.ToEntity(orderDto);
            await _orderRepo.AddAsync(entity);
        }

        // ✅ Update existing order
        public async Task UpdateAsync(OrderDto orderDto)
        {
            var existing = await _orderRepo.GetByIdAsync(orderDto.Id);
            if (existing == null)
                throw new KeyNotFoundException("Order not found");

            existing.TotalPrice = orderDto.TotalPrice;
            existing.OrderDate = orderDto.OrderDate;

            await _orderRepo.UpdateAsync(existing);
        }

        // ✅ Delete order
        public async Task DeleteAsync(int id)
        {
            await _orderRepo.DeleteAsync(id);
        }

        public async Task<int> CreateFromCartAsync(string? userId, List<CartProductDto> cartProducts)
        {
            if (cartProducts == null || !cartProducts.Any())
                throw new ArgumentException("Cart is empty");

            var order = new Order
            {
                UserId = userId,  
                OrderDate = DateTime.Now,
                TotalPrice = cartProducts.Sum(c => c.Price * c.Quantity),
                OrderProducts = cartProducts.Select(c => new OrderProduct
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity
                }).ToList()
            };

            await _orderRepo.AddAsync(order);
            return order.Id;
        }
        public async Task UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order != null)
            {
                order.Status = newStatus;
                await _orderRepo.UpdateAsync(order);
            }
        }


    }
}
