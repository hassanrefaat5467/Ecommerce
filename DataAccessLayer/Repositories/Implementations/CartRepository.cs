using DataAccessLayer.Context;
using DataAccessLayer.Repositories.Interfaces;
using ECommerce.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Implementations
{
    public class CartRepository : ICartRepository
    {
        private readonly EcommerceDbContext _context;

        public CartRepository(EcommerceDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Cart>> GetAllAsync()
        {
            return await _context.Carts.Include(p => p.Id).ToListAsync();
        }

        public async Task<Cart?> GetByIdAsync(int id)
        {
            return await _context.Carts.FirstOrDefaultAsync(p => p.Id == id);

        }

        public async Task AddAsync(Cart cart)
        {
            var currentCart = await _context.Carts.FirstOrDefaultAsync(p => p.Id == cart.Id);
            if (currentCart != null)
            {
                currentCart.Id = cart.Id;
                currentCart.Products = cart.Products;
              


            }
            _context.Carts.Add(cart);
            _context.SaveChanges();
        }

        public async Task DeleteAsync(int id)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(p => id == p.Id);
            if (cart != null)
            {
                _context.Carts.Remove(cart);
            }
            _context.SaveChanges();
        }

        public async Task UpdateAsync(Cart cart)
        {
            _context.Attach(cart).State = EntityState.Modified;
        }

    }
}
