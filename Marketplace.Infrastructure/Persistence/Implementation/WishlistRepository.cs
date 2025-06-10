using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class WishlistRepository : Repository<Wishlist>, IWishlistRepository
{
    private readonly DbSet<Wishlist> _dbSet;
    public WishlistRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Wishlist>();
    }

    public async Task<Wishlist?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
    }
}