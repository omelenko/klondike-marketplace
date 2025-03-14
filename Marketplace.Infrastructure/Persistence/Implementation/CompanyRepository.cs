using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly DbContext _dbContext;

        public CompanyRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати компанію за ID
        public async Task<Chat?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Chat>()
                .Include(c => c.Seller)  // Якщо хочете завантажити Seller разом з компанією
                .Include(c => c.Buyer)   // Якщо хочете завантажити Buyer разом з компанією
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Отримати всі компанії
        public async Task<IEnumerable<Chat>> GetAllAsync()
        {
            return await _dbContext.Set<Chat>()
                .Include(c => c.Seller)
                .Include(c => c.Buyer)
                .ToListAsync();
        }

        // Додати нову компанію
        public async Task AddAsync(Chat company)
        {
            await _dbContext.Set<Chat>().AddAsync(company);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючу компанію
        public async Task UpdateAsync(Chat company)
        {
            _dbContext.Set<Chat>().Update(company);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити компанію за ID
        public async Task DeleteAsync(Guid id)
        {
            var company = await GetByIdAsync(id);
            if (company != null)
            {
                _dbContext.Set<Chat>().Remove(company);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує компанія за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Chat>().AnyAsync(c => c.Id == id);
        }
    }
}
