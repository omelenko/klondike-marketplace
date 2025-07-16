using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class AddressRepository : Repository<Address>, IAddressRepository
{
    private readonly DbSet<Address> _dbSet;

    public AddressRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Address>();
    }

    public async Task<IEnumerable<Address>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
