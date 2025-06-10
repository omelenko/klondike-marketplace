using System.Linq.Expressions;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly DbSet<Product> _dbSet;
    private readonly DbContext _context;

    public ProductRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Product>();
        _context = context;
    }

    public async Task ApproveAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var product = await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        if (product == null)
            throw new InvalidOperationException($"Продукт з ID {id} не знайдено");

        product.Approve(userId);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RejectAsync(Guid id, string reason, CancellationToken cancellationToken)
    {
        var product = await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        if (product == null)
            throw new InvalidOperationException($"Продукт з ID {id} не знайдено");

        product.Reject(reason);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BulkApproveAsync(List<Guid> ids, Guid userId, CancellationToken cancellationToken)
    {
        foreach (var id in ids)
        {
            await ApproveAsync(id, userId, cancellationToken);
        }
    }

    public async Task BulkRejectAsync(List<Guid> ids, string reason, CancellationToken cancellationToken)
    {
        foreach (var id in ids)
        {
            await RejectAsync(id, reason, cancellationToken);
        }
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

    public async Task<int> CountByCategoryAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        return await _dbSet
            .Where(p => p.CategoryId == categoryId)
            .CountAsync(cancellationToken);
    }

    public override async Task<IEnumerable<Product>> GetAllAsync(
        Expression<Func<Product, bool>>? filter = null,
        string? orderBy = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<Product, object>>[] includes)
    {
        IQueryable<Product> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Спеціальна обробка для сортування за ціною
        if (!string.IsNullOrEmpty(orderBy) && orderBy.ToLower() == "price")
        {
            // Завантажуємо дані в пам'ять для сортування за складним типом Money
            var products = await query.ToListAsync(cancellationToken);

            // Сортуємо в пам'яті за полем Price.Amount
            var sortedProducts = descending
                ? products.OrderByDescending(p => p.Price.Amount)
                : products.OrderBy(p => p.Price.Amount);

            // Застосовуємо пагінацію, якщо потрібно
            if (page.HasValue && pageSize.HasValue)
            {
                sortedProducts = (IOrderedEnumerable<Product>)sortedProducts
                    .Skip((page.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);
            }

            return sortedProducts;
        }
        else
        {
            // Стандартна обробка для інших полів
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = descending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }

            if (page.HasValue && pageSize.HasValue)
            {
                query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}