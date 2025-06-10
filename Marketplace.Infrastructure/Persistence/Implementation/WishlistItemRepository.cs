using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class WishlistItemRepository : Repository<WishlistItem>, IWishlistItemRepository
{
    private readonly DbSet<WishlistItem> _dbSet;
    private readonly DbContext _context;
    public WishlistItemRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<WishlistItem>();
        _context = context;
    }

    public async Task<IEnumerable<WishlistItem>> GetByWishlistIdAsync(Guid wishlistId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ci => ci.WishlistId == wishlistId)
            .Include(ci => ci.Product)
            .ToListAsync(cancellationToken);
    }

    public async Task<WishlistItem?> GetByWishlistIdAndProductIdAsync(Guid wishlistId, Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(ci => ci.WishlistId == wishlistId && ci.ProductId == productId, cancellationToken);
    }

    public async Task DeleteByWishlistIdAsync(Guid wishlistId, CancellationToken cancellationToken = default)
    {
        var items = await _dbSet
            .Where(ci => ci.WishlistId == wishlistId)
            .ToListAsync(cancellationToken);

        _dbSet.RemoveRange(items);
        await _context.SaveChangesAsync(cancellationToken);
    }
}