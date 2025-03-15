using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface ICompanyUserRepository
{
        //Task<CompanyUser?> GetByIdAsync(Guid id);
        //Task<IEnumerable<CompanyUser>> GetAllAsync();
        Task AddAsync(CompanyUser companyUser);
        Task UpdateAsync(CompanyUser companyUser);
        //Task DeleteAsync(Guid id);
        //Task<bool> ExistsAsync(Guid id);
}
