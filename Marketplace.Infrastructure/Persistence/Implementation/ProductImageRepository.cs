using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class ProductImageRepository : Repository<ProductImage>, IProductImageRepository
{
    public ProductImageRepository(MarketplaceDbContext context) : base(context)
    {
    }
}