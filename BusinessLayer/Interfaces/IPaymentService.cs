using BusinessLayer.DTOs;

namespace BusinessLayer.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIdAsync(int id);
        Task AddAsync(PaymentDto paymentDto);
    }
}
