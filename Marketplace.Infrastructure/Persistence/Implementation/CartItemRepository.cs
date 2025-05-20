﻿using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class CartItemRepository : Repository<CartItem>, ICartItemRepository
{
    private readonly DbSet<CartItem> _dbSet;
    private readonly DbContext _context;

    public CartItemRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<CartItem>();
        _context = context;
    }

    public async Task<IEnumerable<CartItem>> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ci => ci.CartId == cartId)
            .Include(ci => ci.Product)
            .ToListAsync(cancellationToken);
    }

    public async Task<CartItem?> GetByCartIdAndProductIdAsync(Guid cartId, Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == productId, cancellationToken);
    }

    public async Task DeleteByCartIdAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        var items = await _dbSet
            .Where(ci => ci.CartId == cartId)
            .ToListAsync(cancellationToken);

        _dbSet.RemoveRange(items);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
