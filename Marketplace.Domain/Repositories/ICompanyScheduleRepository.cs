using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

interface ICompanyScheduleRepository
{
        Task<CompanySchedule?> GetByIdAsync(Guid id);
        Task<IEnumerable<CompanySchedule>> GetAllAsync();
        Task AddAsync(CompanySchedule companySchedule);
        Task UpdateAsync(CompanySchedule companySchedule);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
