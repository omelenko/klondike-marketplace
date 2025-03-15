using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly DbContext _dbContext;

        public FavoriteRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати обране за ID
        public async Task<Favorite?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Favorite>()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // Отримати всі обрані
        public async Task<IEnumerable<Favorite>> GetAllAsync()
        {
            return await _dbContext.Set<Favorite>()
                .ToListAsync();
        }

        // Додати нове обране
        public async Task AddAsync(Favorite favorite)
        {
            await _dbContext.Set<Favorite>().AddAsync(favorite);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуюче обране
        public async Task UpdateAsync(Favorite favorite)
        {
            _dbContext.Set<Favorite>().Update(favorite);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити обране за ID
        public async Task DeleteAsync(Guid id)
        {
            var favorite = await GetByIdAsync(id);
            if (favorite != null)
            {
                _dbContext.Set<Favorite>().Remove(favorite);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує обране за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Favorite>().AnyAsync(f => f.Id == id);
        }
    }
}
