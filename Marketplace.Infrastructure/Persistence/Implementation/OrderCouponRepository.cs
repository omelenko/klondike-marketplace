using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class OrderCouponRepository : IOrderCouponRepository
    {
        private readonly DbContext _dbContext;

        public OrderCouponRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати купон замовлення за ID
        public async Task<OrderCoupon?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<OrderCoupon>()
                .FirstOrDefaultAsync(oc => oc.Id == id);
        }

        // Отримати всі купони замовлень
        public async Task<IEnumerable<OrderCoupon>> GetAllAsync()
        {
            return await _dbContext.Set<OrderCoupon>()
                .ToListAsync();
        }

        // Додати новий купон замовлення
        public async Task AddAsync(OrderCoupon orderCoupon)
        {
            await _dbContext.Set<OrderCoupon>().AddAsync(orderCoupon);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий купон замовлення
        public async Task UpdateAsync(OrderCoupon orderCoupon)
        {
            _dbContext.Set<OrderCoupon>().Update(orderCoupon);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити купон замовлення за ID
        public async Task DeleteAsync(Guid id)
        {
            var orderCoupon = await GetByIdAsync(id);
            if (orderCoupon != null)
            {
                _dbContext.Set<OrderCoupon>().Remove(orderCoupon);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує купон замовлення за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<OrderCoupon>().AnyAsync(oc => oc.Id == id);
        }
    }
}