using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly DbContext _dbContext;

        public WishlistRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати список бажань за ID
        public async Task<Wishlist?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Wishlist>()
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        // Отримати всі списки бажань
        public async Task<IEnumerable<Wishlist>> GetAllAsync()
        {
            return await _dbContext.Set<Wishlist>()
                .ToListAsync();
        }

        // Додати новий список бажань
        public async Task AddAsync(Wishlist wishlist)
        {
            await _dbContext.Set<Wishlist>().AddAsync(wishlist);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий список бажань
        public async Task UpdateAsync(Wishlist wishlist)
        {
            _dbContext.Set<Wishlist>().Update(wishlist);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити список бажань за ID
        public async Task DeleteAsync(Guid id)
        {
            var wishlist = await GetByIdAsync(id);
            if (wishlist != null)
            {
                _dbContext.Set<Wishlist>().Remove(wishlist);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує список бажань за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Wishlist>().AnyAsync(w => w.Id == id);
        }
    }
}