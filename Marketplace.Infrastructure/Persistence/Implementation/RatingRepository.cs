using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class RatingRepository : IRatingRepository
    {
        private readonly DbContext _dbContext;

        public RatingRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати рейтинг за ID
        public async Task<Rating?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Rating>()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Отримати всі рейтинги
        public async Task<IEnumerable<Rating>> GetAllAsync()
        {
            return await _dbContext.Set<Rating>()
                .ToListAsync();
        }

        // Додати новий рейтинг
        public async Task AddAsync(Rating rating)
        {
            await _dbContext.Set<Rating>().AddAsync(rating);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий рейтинг
        public async Task UpdateAsync(Rating rating)
        {
            _dbContext.Set<Rating>().Update(rating);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити рейтинг за ID
        public async Task DeleteAsync(Guid id)
        {
            var rating = await GetByIdAsync(id);
            if (rating != null)
            {
                _dbContext.Set<Rating>().Remove(rating);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує рейтинг за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Rating>().AnyAsync(r => r.Id == id);
        }
    }
}