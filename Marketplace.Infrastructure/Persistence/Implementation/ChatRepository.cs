using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Implementation
{
    public class ChatRepository : IChatRepository
    {
        private readonly DbContext _dbContext;

        public ChatRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Chat?> GetByIdAsync(Guid id)
        {
            var chat = await _dbContext.Set<Chat>()
                .Include(c => c.Seller)   // Підтягуємо продавця
                .Include(c => c.Buyer)    // Підтягуємо покупця
                .Include(c => c.Messages) // Підтягуємо всі повідомлення
                .FirstOrDefaultAsync(c => c.Id == id);

            if (chat != null)
            {
                // Фільтруємо непрочитані повідомлення
                chat.Messages = chat.Messages.Where(m => !m.IsRead).ToList();
            }

            return chat;
        }

        public async Task<IEnumerable<Chat>> GetAllAsync()
        {
            return await _dbContext.Set<Chat>()
                .Include(c => c.Seller)  // Підтягуємо продавця
                .Include(c => c.Buyer)   // Підтягуємо покупця
                .Include(c => c.Messages) // Підтягуємо всі повідомлення
                .ToListAsync();
        }

        public async Task AddAsync(Chat chat)
        {
            if (chat == null)
                throw new ArgumentNullException(nameof(chat));

            await _dbContext.Set<Chat>().AddAsync(chat);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Chat chat)
        {
            if (chat == null)
                throw new ArgumentNullException(nameof(chat));

            _dbContext.Set<Chat>().Update(chat);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var chat = await GetByIdAsync(id);
            if (chat == null)
                throw new KeyNotFoundException($"Chat with id {id} not found.");

            _dbContext.Set<Chat>().Remove(chat);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Chat>().AnyAsync(c => c.Id == id);
        }
    }
}
