using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string Slug, CancellationToken cancellationToken, params Expression<Func<Category, object>>[] includes);
    Task<IEnumerable<Category>> GetSubcategoriesAsync(Guid parentId, CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includes);
    Task<IEnumerable<Category>> GetRootCategoriesAsync(CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includes);

    // Новий метод для отримання всіх підкатегорій рекурсивно
    Task<IEnumerable<Category>> GetAllSubcategoriesRecursiveAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
