using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    private readonly DbSet<Order> _dbSet;

    public OrderRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Order>();
    }

    public async Task<List<Guid>> GetOrderIdsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(o => o.CustomerId == userId)
            .Select(o => o.Id)
            .ToListAsync(cancellationToken);
    }
}