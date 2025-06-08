using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IWishlistItemRepository : IRepository<WishlistItem>
{
    Task<IEnumerable<WishlistItem>> GetByWishlistIdAsync(Guid wishlistId, CancellationToken cancellationToken = default);
    Task<WishlistItem?> GetByWishlistIdAndProductIdAsync(Guid wishlistId, Guid productId, CancellationToken cancellationToken = default);
    Task DeleteByWishlistIdAsync(Guid wishlistId, CancellationToken cancellationToken = default);

}
