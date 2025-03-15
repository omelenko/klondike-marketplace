using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface ICategoryRepository
{
        Task<Category?> GetByIdAsync(Guid id);
        Task<IEnumerable<Category>> GetAllAsync();
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
