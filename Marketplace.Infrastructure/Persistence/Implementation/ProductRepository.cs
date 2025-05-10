using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly DbSet<Product> _dbSet;
    public ProductRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Product>();
    }

    public async Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken, params Expression<Func<Product, object>>[] includes)
    {
        IQueryable<Product> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        var products = await query.ToListAsync(cancellationToken);

        return products.FirstOrDefault(c => c.Slug.Value == slug);
    }
    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(Guid categoryId, CancellationToken cancellationToken, params Expression<Func<Product, object>>[] includes)
    {
        IQueryable<Product> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.Where(p => p.CategoryId == categoryId).ToListAsync(cancellationToken);
    }
}