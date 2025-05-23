using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class SellerRequestRepository : Repository<SellerRequest>, ISellerRequestRepository
{
    private readonly MarketplaceDbContext _context;
    private readonly DbSet<SellerRequest> _dbSet;
    public SellerRequestRepository(MarketplaceDbContext context) : base(context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<SellerRequest>();
    }
    public async Task ApproveAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            entity.Approve(userId);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RejectAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            entity.Reject(userId);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RejectAsync(Guid id, Guid userId, string? reason, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            entity.Reject(userId, reason);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
