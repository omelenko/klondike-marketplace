using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class OrderCouponRepository : Repository<OrderCoupon>, IOrderCouponRepository
{
    public OrderCouponRepository(MarketplaceDbContext context) : base(context)
    {
    }
}