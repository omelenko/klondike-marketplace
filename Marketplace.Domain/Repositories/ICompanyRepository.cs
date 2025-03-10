using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

interface ICompanyRepository
{
        Task<Chat?> GetByIdAsync(Guid id);
        Task<IEnumerable<Chat>> GetAllAsync();
        Task AddAsync(Chat company);
        Task UpdateAsync(Chat company);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
