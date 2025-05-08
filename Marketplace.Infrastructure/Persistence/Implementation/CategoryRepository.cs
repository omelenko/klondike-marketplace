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

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        var categories = await query.ToListAsync(cancellationToken);

        return categories.FirstOrDefault(c => c.Slug.Value == slug);
    }

    public async Task<IEnumerable<Category>> GetSubcategoriesAsync(Guid parentId, CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.Where(c => c.ParentId == parentId).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Category>> GetRootCategoriesAsync(CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.Where(c => c.ParentId == null).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Category>> GetAllSubcategoriesRecursiveAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        // Отримуємо всі категорії з бази даних для ефективності
        // (щоб уникнути багатьох запитів при рекурсивному обході)
        var allCategories = await _dbSet.ToListAsync(cancellationToken);

        // Список для зберігання результатів
        var result = new List<Category>();

        // Рекурсивно збираємо всі підкатегорії
        CollectSubcategories(categoryId, allCategories, result);

        return result;
    }

    private void CollectSubcategories(Guid parentId, List<Category> allCategories, List<Category> result)
    {
        // Знаходимо безпосередні підкатегорії поточної категорії
        var directSubcategories = allCategories.Where(c => c.ParentId == parentId).ToList();

        // Додаємо їх до результату
        result.AddRange(directSubcategories);

        // Рекурсивно обробляємо кожну підкатегорію
        foreach (var subcategory in directSubcategories)
        {
            CollectSubcategories(subcategory.Id, allCategories, result);
        }
    }
}