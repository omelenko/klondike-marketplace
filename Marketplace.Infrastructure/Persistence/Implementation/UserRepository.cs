using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _dbContext;

        public UserRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати користувача за ID
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<User>()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // Отримати всіх користувачів
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbContext.Set<User>()
                .ToListAsync();
        }

        // Додати нового користувача
        public async Task AddAsync(User user)
        {
            await _dbContext.Set<User>().AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючого користувача
        public async Task UpdateAsync(User user)
        {
            _dbContext.Set<User>().Update(user);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити користувача за ID
        public async Task DeleteAsync(Guid id)
        {
            var user = await GetByIdAsync(id);
            if (user != null)
            {
                _dbContext.Set<User>().Remove(user);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує користувач за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<User>().AnyAsync(u => u.Id == id);
        }
    }
}