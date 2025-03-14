using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly DbContext _dbContext;

        public NotificationRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати сповіщення за ID
        public async Task<Notification?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Notification>()
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        // Отримати всі сповіщення
        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _dbContext.Set<Notification>()
                .ToListAsync();
        }

        // Додати нове сповіщення
        public async Task AddAsync(Notification notification)
        {
            await _dbContext.Set<Notification>().AddAsync(notification);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуюче сповіщення
        public async Task UpdateAsync(Notification notification)
        {
            _dbContext.Set<Notification>().Update(notification);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити сповіщення за ID
        public async Task DeleteAsync(Guid id)
        {
            var notification = await GetByIdAsync(id);
            if (notification != null)
            {
                _dbContext.Set<Notification>().Remove(notification);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує сповіщення за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Notification>().AnyAsync(n => n.Id == id);
        }
    }
}