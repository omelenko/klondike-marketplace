using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class OrderNoteRepository : Repository<OrderNote>, IOrderNoteRepository
{
    private readonly DbSet<OrderNote> _dbSet;

    public OrderNoteRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<OrderNote>();
    }

    public async Task<List<OrderNote>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(note => note.OrderId == orderId)
            .OrderByDescending(note => note.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
