using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly DbContext _dbContext;

        public PaymentRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати платіж за ID
        public async Task<Payment?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Payment>()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Отримати всі платежі
        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _dbContext.Set<Payment>()
                .ToListAsync();
        }

        // Додати новий платіж
        public async Task AddAsync(Payment payment)
        {
            await _dbContext.Set<Payment>().AddAsync(payment);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий платіж
        public async Task UpdateAsync(Payment payment)
        {
            _dbContext.Set<Payment>().Update(payment);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити платіж за ID
        public async Task DeleteAsync(Guid id)
        {
            var payment = await GetByIdAsync(id);
            if (payment != null)
            {
                _dbContext.Set<Payment>().Remove(payment);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує платіж за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Payment>().AnyAsync(p => p.Id == id);
        }
    }
}