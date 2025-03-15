using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class CouponRepository : Repository<Coupon>, ICouponRepository
{
    public CouponRepository(MarketplaceDbContext context) : base(context)
    {
    }
}