using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(MarketplaceDbContext context) : base(context)
    {
    }
}
