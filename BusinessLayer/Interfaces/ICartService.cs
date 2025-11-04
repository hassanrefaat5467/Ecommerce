using EcommerceManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
