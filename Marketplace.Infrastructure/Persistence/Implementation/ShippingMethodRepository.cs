using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class ShippingMethodRepository : Repository<ShippingMethod>, IShippingMethodRepository
{
    public ShippingMethodRepository(MarketplaceDbContext context) : base(context)
    {
    }
}