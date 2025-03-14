using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IWishlistRepository
{
        Task<Wishlist?> GetByIdAsync(Guid id);
        Task<IEnumerable<Wishlist>> GetAllAsync();
        Task AddAsync(Wishlist wishlist);
        Task UpdateAsync(Wishlist wishlist);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
