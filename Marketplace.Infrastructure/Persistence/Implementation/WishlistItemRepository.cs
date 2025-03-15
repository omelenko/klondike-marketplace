using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class WishlistItemRepository : IWishlistItemRepository
    {
        private readonly DbContext _dbContext;

        public WishlistItemRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати елемент списку бажань за ID
        public async Task<WishlistItem?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<WishlistItem>()
                .FirstOrDefaultAsync(wi => wi.Id == id);
        }

        // Отримати всі елементи списків бажань
        public async Task<IEnumerable<WishlistItem>> GetAllAsync()
        {
            return await _dbContext.Set<WishlistItem>()
                .ToListAsync();
        }

        // Додати новий елемент списку бажань
        public async Task AddAsync(WishlistItem wishlistItem)
        {
            await _dbContext.Set<WishlistItem>().AddAsync(wishlistItem);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий елемент списку бажань
        public async Task UpdateAsync(WishlistItem wishlistItem)
        {
            _dbContext.Set<WishlistItem>().Update(wishlistItem);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити елемент списку бажань за ID
        public async Task DeleteAsync(Guid id)
        {
            var wishlistItem = await GetByIdAsync(id);
            if (wishlistItem != null)
            {
                _dbContext.Set<WishlistItem>().Remove(wishlistItem);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує елемент списку бажань за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<WishlistItem>().AnyAsync(wi => wi.Id == id);
        }
    }
}