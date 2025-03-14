using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DbContext _dbContext;

        public OrderRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати замовлення за ID
        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Order>()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        // Отримати всі замовлення
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _dbContext.Set<Order>()
                .ToListAsync();
        }

        // Додати нове замовлення
        public async Task AddAsync(Order order)
        {
            await _dbContext.Set<Order>().AddAsync(order);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуюче замовлення
        public async Task UpdateAsync(Order order)
        {
            _dbContext.Set<Order>().Update(order);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити замовлення за ID
        public async Task DeleteAsync(Guid id)
        {
            var order = await GetByIdAsync(id);
            if (order != null)
            {
                _dbContext.Set<Order>().Remove(order);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує замовлення за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Order>().AnyAsync(o => o.Id == id);
        }
    }
}