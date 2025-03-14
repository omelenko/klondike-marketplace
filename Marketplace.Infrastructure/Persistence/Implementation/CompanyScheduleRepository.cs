using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class CompanyScheduleRepository : ICompanyScheduleRepository
    {
        private readonly DbContext _dbContext;

        public CompanyScheduleRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати розклад компанії за ID
        public async Task<CompanySchedule?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<CompanySchedule>()
                .FirstOrDefaultAsync(cs => cs.Id == id);
        }

        // Отримати всі розклади компаній
        public async Task<IEnumerable<CompanySchedule>> GetAllAsync()
        {
            return await _dbContext.Set<CompanySchedule>()
                .ToListAsync();
        }

        // Додати новий розклад компанії
        public async Task AddAsync(CompanySchedule companySchedule)
        {
            await _dbContext.Set<CompanySchedule>().AddAsync(companySchedule);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий розклад компанії
        public async Task UpdateAsync(CompanySchedule companySchedule)
        {
            _dbContext.Set<CompanySchedule>().Update(companySchedule);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити розклад компанії за ID
        public async Task DeleteAsync(Guid id)
        {
            var companySchedule = await GetByIdAsync(id);
            if (companySchedule != null)
            {
                _dbContext.Set<CompanySchedule>().Remove(companySchedule);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує розклад компанії за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<CompanySchedule>().AnyAsync(cs => cs.Id == id);
        }
    }
}
