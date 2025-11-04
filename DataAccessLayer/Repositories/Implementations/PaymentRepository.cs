using DataAccessLayer.Context;
using DataAccessLayer.Repositories.Interfaces;
using ECommerce.DAL.Entities;
using EcommerceManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly EcommerceDbContext _context;

        public PaymentRepository(EcommerceDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _context.Payments.Include(p => p.Id).ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.Id == id);

        }

        public async Task AddAsync(Payment Payment)
        {
            var currentPayment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == Payment.Id);
            if (currentPayment != null)
            {
                currentPayment.Id = Payment.Id;
                currentPayment.PaymentDate = DateTime.Now;
                currentPayment.PaymentStatus= Payment.PaymentStatus; 
                currentPayment.Amount = Payment.Amount;
                currentPayment.PaymentMethod= Payment.PaymentMethod;

            }
            _context.Payments.Add(Payment);
            _context.SaveChanges();
        }

        public async Task DeleteAsync(int id)
        {
            var Payment = await _context.Payments.FirstOrDefaultAsync(p => id == p.Id);
            if (Payment != null)
            {
                _context.Payments.Remove(Payment);
            }
            _context.SaveChanges();
        }

        public async Task UpdateAsync(Payment Payment)
        {
            _context.Attach(Payment).State = EntityState.Modified;
        }
    }
}
