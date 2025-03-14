using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class CouponRepository : ICouponRepository
    {
        private readonly DbContext _dbContext;

        public CouponRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати купон за ID
        public async Task<Coupon?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Coupon>()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Отримати всі купони
        public async Task<IEnumerable<Coupon>> GetAllAsync()
        {
            return await _dbContext.Set<Coupon>()
                .ToListAsync();
        }

        // Додати новий купон
        public async Task AddAsync(Coupon coupon)
        {
            await _dbContext.Set<Coupon>().AddAsync(coupon);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий купон
        public async Task UpdateAsync(Coupon coupon)
        {
            _dbContext.Set<Coupon>().Update(coupon);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити купон за ID
        public async Task DeleteAsync(Guid id)
        {
            var coupon = await GetByIdAsync(id);
            if (coupon != null)
            {
                _dbContext.Set<Coupon>().Remove(coupon);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує купон за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Coupon>().AnyAsync(c => c.Id == id);
        }
    }
}
