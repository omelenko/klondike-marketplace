using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly DbContext _dbContext;

        public ReviewRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати відгук за ID
        public async Task<Review?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Review>()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Отримати всі відгуки
        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _dbContext.Set<Review>()
                .ToListAsync();
        }

        // Додати новий відгук
        public async Task AddAsync(Review review)
        {
            await _dbContext.Set<Review>().AddAsync(review);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий відгук
        public async Task UpdateAsync(Review review)
        {
            _dbContext.Set<Review>().Update(review);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити відгук за ID
        public async Task DeleteAsync(Guid id)
        {
            var review = await GetByIdAsync(id);
            if (review != null)
            {
                _dbContext.Set<Review>().Remove(review);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує відгук за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Review>().AnyAsync(r => r.Id == id);
        }
    }
}