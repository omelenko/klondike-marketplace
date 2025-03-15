using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class ShippingMethodRepository : IShippingMethodRepository
    {
        private readonly DbContext _dbContext;

        public ShippingMethodRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати метод доставки за ID
        public async Task<ShippingMethod?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<ShippingMethod>()
                .FirstOrDefaultAsync(sm => sm.Id == id);
        }

        // Отримати всі методи доставки
        public async Task<IEnumerable<ShippingMethod>> GetAllAsync()
        {
            return await _dbContext.Set<ShippingMethod>()
                .ToListAsync();
        }

        // Додати новий метод доставки
        public async Task AddAsync(ShippingMethod shippingMethod)
        {
            await _dbContext.Set<ShippingMethod>().AddAsync(shippingMethod);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий метод доставки
        public async Task UpdateAsync(ShippingMethod shippingMethod)
        {
            _dbContext.Set<ShippingMethod>().Update(shippingMethod);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити метод доставки за ID
        public async Task DeleteAsync(Guid id)
        {
            var shippingMethod = await GetByIdAsync(id);
            if (shippingMethod != null)
            {
                _dbContext.Set<ShippingMethod>().Remove(shippingMethod);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує метод доставки за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<ShippingMethod>().AnyAsync(sm => sm.Id == id);
        }
    }
}