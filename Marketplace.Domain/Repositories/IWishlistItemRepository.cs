using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

interface IWishlistItemRepository
{
        Task<WishlistItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<WishlistItem>> GetAllAsync();
        Task AddAsync(WishlistItem wishlistItem);
        Task UpdateAsync(WishlistItem wishlistItem);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
