using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly DbContext _dbContext;

        public MessageRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати повідомлення за ID
        public async Task<Message?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Message>()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        // Отримати всі повідомлення
        public async Task<IEnumerable<Message>> GetAllAsync()
        {
            return await _dbContext.Set<Message>()
                .ToListAsync();
        }

        // Додати нове повідомлення
        public async Task AddAsync(Message message)
        {
            await _dbContext.Set<Message>().AddAsync(message);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуюче повідомлення
        public async Task UpdateAsync(Message message)
        {
            _dbContext.Set<Message>().Update(message);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити повідомлення за ID
        public async Task DeleteAsync(Guid id)
        {
            var message = await GetByIdAsync(id);
            if (message != null)
            {
                _dbContext.Set<Message>().Remove(message);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує повідомлення за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Message>().AnyAsync(m => m.Id == id);
        }
    }
}