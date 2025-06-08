using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IWishlistRepository : IRepository<Wishlist>
{
    Task<Wishlist?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
