using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class CompanyRepository : Repository<Company>, ICompanyRepository
{
    private readonly DbSet<Company> _dbSet;
    public CompanyRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Company>();
    }

    public async Task<Company?> GetBySlugAsync(string slug, CancellationToken cancellationToken, params Expression<Func<Company, object>>[] includes)
    {
        IQueryable<Company> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        var companies = await query.ToListAsync(cancellationToken);

        return companies.FirstOrDefault(c => c.Slug.Value == slug);
    }
}
