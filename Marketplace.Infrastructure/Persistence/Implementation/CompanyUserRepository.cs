using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class CompanyUserRepository : ICompanyUserRepository
    {
        private readonly DbContext _dbContext;

        public CompanyUserRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати компанію користувача за ID
        public async Task<CompanyUser?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<CompanyUser>()
                .FirstOrDefaultAsync(cu => cu.CompanyId == id);
        }

        // Отримати всіх користувачів компаній
        public async Task<IEnumerable<CompanyUser>> GetAllAsync()
        {
            return await _dbContext.Set<CompanyUser>()
                .ToListAsync();
        }

        // Додати нового користувача компанії
        public async Task AddAsync(CompanyUser companyUser)
        {
            await _dbContext.Set<CompanyUser>().AddAsync(companyUser);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючого користувача компанії
        public async Task UpdateAsync(CompanyUser companyUser)
        {
            _dbContext.Set<CompanyUser>().Update(companyUser);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити користувача компанії за ID
        public async Task DeleteAsync(Guid id)
        {
            var companyUser = await GetByIdAsync(id);
            if (companyUser != null)
            {
                _dbContext.Set<CompanyUser>().Remove(companyUser);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує користувач компанії за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<CompanyUser>().AnyAsync(cu => cu.CompanyId == id);
        }
    }
}
