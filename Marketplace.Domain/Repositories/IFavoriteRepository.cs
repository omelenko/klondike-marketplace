using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IFavoriteRepository
{
        Task<Favorite?> GetByIdAsync(Guid id);
        Task<IEnumerable<Favorite>> GetAllAsync();
        Task AddAsync(Favorite favorite);
        Task UpdateAsync(Favorite favorite);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
