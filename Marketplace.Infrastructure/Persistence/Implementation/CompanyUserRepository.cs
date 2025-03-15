using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class CompanyUserRepository : Repository<CompanyUser>, ICompanyUserRepository
{
    public CompanyUserRepository(MarketplaceDbContext context) : base(context)
    {
    }
}