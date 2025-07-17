using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    private readonly DbSet<Category> _dbSet;
    private readonly MarketplaceDbContext _context;

    public CategoryRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Category>();
        _context = context;
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Оскільки Slug - це ValueObject, нам потрібно завантажити дані і фільтрувати в пам'яті
        var categories = await query.ToListAsync(cancellationToken);
        return categories.FirstOrDefault(c => c.Slug.Value == slug);
    }

    public async Task<IEnumerable<Category>> GetSubcategoriesAsync(
        Guid parentId,
        string? filter = null,
        string? orderBy = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet.Where(c => c.ParentId == parentId);

        // Додаємо включення (includes)
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Додаємо фільтрацію, якщо потрібно
        if (!string.IsNullOrEmpty(filter))
        {
            // Фільтруємо тільки за Name, оскільки Slug - це ValueObject
            query = query.Where(c => c.Name.Contains(filter));
        }

        // Додаємо сортування, якщо потрібно
        if (!string.IsNullOrEmpty(orderBy))
        {
            // Перевіряємо, чи існує властивість для сортування
            switch (orderBy.ToLower())
            {
                case "name":
                    query = descending
                        ? query.OrderByDescending(c => c.Name)
                        : query.OrderBy(c => c.Name);
                    break;
                default:
                    // За замовчуванням сортуємо за ім'ям
                    query = query.OrderBy(c => c.Name);
                    break;
            }
        }
        else
        {
            // За замовчуванням сортуємо за ім'ям
            query = query.OrderBy(c => c.Name);
        }

        // Додаємо пагінацію, якщо потрібно
        if (page.HasValue && pageSize.HasValue)
        {
            query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Category>> GetRootCategoriesAsync(
        string? filter = null,
        string? orderBy = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<Category, object>>[] includes)
    {
        IQueryable<Category> query = _dbSet.Where(c => c.ParentId == null);

        // Додаємо включення (includes)
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Додаємо фільтрацію, якщо потрібно
        if (!string.IsNullOrEmpty(filter))
        {
            // Фільтруємо тільки за Name, оскільки Slug - це ValueObject
            query = query.Where(c => c.Name.Contains(filter));
        }

        // Додаємо сортування, якщо потрібно
        if (!string.IsNullOrEmpty(orderBy))
        {
            // Перевіряємо, чи існує властивість для сортування
            switch (orderBy.ToLower())
            {
                case "name":
                    query = descending
                        ? query.OrderByDescending(c => c.Name)
                        : query.OrderBy(c => c.Name);
                    break;
                default:
                    // За замовчуванням сортуємо за ім'ям
                    query = query.OrderBy(c => c.Name);
                    break;
            }
        }
        else
        {
            // За замовчуванням сортуємо за ім'ям
            query = query.OrderBy(c => c.Name);
        }

        // Додаємо пагінацію, якщо потрібно
        if (page.HasValue && pageSize.HasValue)
        {
            query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
        }

        return await query.ToListAsync(cancellationToken);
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

    public async Task<string> GetCategoryHierarchyAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        var category = await _dbSet.Include(c => c.Parent).FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken);

        if (category == null)
            return "Unknown";

        var hierarchy = new List<string>();
        var current = category;

        // Збираємо ієрархію від поточної категорії до кореневої
        while (current != null && !cancellationToken.IsCancellationRequested)
        {
            hierarchy.Insert(0, current.Name); // Вставляємо на початок для правильного порядку

            if (current.ParentId.HasValue)
            {
                try
                {
                    current = await _dbSet.FirstOrDefaultAsync(c => c.Id == current.ParentId.Value, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // Якщо операція скасована, повертаємо те, що вже зібрали
                    break;
                }
            }
            else
            {
                current = null;
            }
        }

        return string.Join(" > ", hierarchy);
    }

    public async Task<bool> HasSubcategoriesAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(c => c.ParentId == categoryId, cancellationToken);
    }

    public async Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Products.AnyAsync(p => p.CategoryId == categoryId, cancellationToken);
    }
}