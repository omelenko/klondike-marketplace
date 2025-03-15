using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class RatingRepository : Repository<Rating>, IRatingRepository
{
    public RatingRepository(MarketplaceDbContext context) : base(context)
    {
    }
}