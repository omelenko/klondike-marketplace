using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IRatingRepository
{
        Task<Rating?> GetByIdAsync(Guid id);
        Task<IEnumerable<Rating>> GetAllAsync();
        Task AddAsync(Rating rating);
        Task UpdateAsync(Rating rating);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
