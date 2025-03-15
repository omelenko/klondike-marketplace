using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class AddressRepository : Repository<Address>, IAddressRepository
{
    public AddressRepository(MarketplaceDbContext context) : base(context)
    {
    }
}
