using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string Slug, CancellationToken cancellationToken, params Expression<Func<Category, object>>[] includes);
    Task<IEnumerable<Category>> GetSubcategoriesAsync(
        Guid parentId,
        string? filter = null,
        string? orderBy = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<Category, object>>[] includes);
    Task<IEnumerable<Category>> GetRootCategoriesAsync(
        string? filter = null,
        string? orderBy = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<Category, object>>[] includes);

    // Новий метод для отримання всіх підкатегорій рекурсивно
    Task<IEnumerable<Category>> GetAllSubcategoriesRecursiveAsync(Guid categoryId, CancellationToken cancellationToken = default);

    // Метод для отримання повної ієрархії категорії (Parent > Child)
    Task<string> GetCategoryHierarchyAsync(Guid categoryId, CancellationToken cancellationToken = default);

    // Методи для перевірки зв'язків перед видаленням
    Task<bool> HasSubcategoriesAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
