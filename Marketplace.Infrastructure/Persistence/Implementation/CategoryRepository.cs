using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    private readonly DbSet<Category> _dbSet;
    public CategoryRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Category>();
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken, params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        var categories = await query.ToListAsync(cancellationToken);

        return categories.FirstOrDefault(c => c.Slug.Value == slug);
    }
}
