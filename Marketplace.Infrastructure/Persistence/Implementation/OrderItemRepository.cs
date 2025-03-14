using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly DbContext _dbContext;

        public OrderItemRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати елемент замовлення за ID
        public async Task<OrderItem?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<OrderItem>()
                .FirstOrDefaultAsync(oi => oi.Id == id);
        }

        // Отримати всі елементи замовлень
        public async Task<IEnumerable<OrderItem>> GetAllAsync()
        {
            return await _dbContext.Set<OrderItem>()
                .ToListAsync();
        }

        // Додати новий елемент замовлення
        public async Task AddAsync(OrderItem orderItem)
        {
            await _dbContext.Set<OrderItem>().AddAsync(orderItem);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий елемент замовлення
        public async Task UpdateAsync(OrderItem orderItem)
        {
            _dbContext.Set<OrderItem>().Update(orderItem);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити елемент замовлення за ID
        public async Task DeleteAsync(Guid id)
        {
            var orderItem = await GetByIdAsync(id);
            if (orderItem != null)
            {
                _dbContext.Set<OrderItem>().Remove(orderItem);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує елемент замовлення за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<OrderItem>().AnyAsync(oi => oi.Id == id);
        }
    }
}