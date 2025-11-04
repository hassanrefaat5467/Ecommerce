using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using DataAccessLayer.Repositories.Interfaces;

using EcommerceManagement.BLL.Mappers;

namespace ECommerce.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;

        public PaymentService(IPaymentRepository paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var payments = await _paymentRepo.GetAllAsync();
            return payments.Select(PaymentMapper.ToDto);
        }

        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var payment = await _paymentRepo.GetByIdAsync(id);
            return payment == null ? null : PaymentMapper.ToDto(payment);
        }

        public async Task AddAsync(PaymentDto paymentDto)
        {
            if (paymentDto.Amount <= 0)
                throw new ArgumentException("Amount must be greater than zero");

            var entity = PaymentMapper.ToEntity(paymentDto);
            await _paymentRepo.AddAsync(entity);
        }
    }
}
