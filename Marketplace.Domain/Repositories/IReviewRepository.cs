using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IReviewRepository
{
        Task<Review?> GetByIdAsync(Guid id);
        Task<IEnumerable<Review>> GetAllAsync();
        Task AddAsync(Review review);
        Task UpdateAsync(Review review);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
