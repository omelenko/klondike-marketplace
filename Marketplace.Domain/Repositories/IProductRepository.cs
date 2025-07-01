using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetAllAsync(
        Expression<Func<Product, bool>>? filter = null,
        string? orderBy = null,
        string? status = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<Product, object>>[] includes);
    Task<Product?> GetBySlugAsync(string Slug, CancellationToken cancellationToken, params Expression<Func<Product, object>>[] includes);
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(Guid categoryId, CancellationToken cancellationToken, params Expression<Func<Product, object>>[] includes);
    Task<int> CountByCategoryAsync(Guid categoryId, CancellationToken cancellationToken);

    Task ApproveAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task RejectAsync(Guid id, string reason, CancellationToken cancellationToken);
    Task BulkApproveAsync(List<Guid> ids, Guid userId, CancellationToken cancellationToken);
    Task BulkRejectAsync(List<Guid> ids, string reason, CancellationToken cancellationToken);

    Task<PagedResult<Product>> GetPagedWithCategoryHierarchyAsync(
        Expression<Func<Product, bool>>? filter = null,
        string? orderBy = null,
        bool descending = false,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default);

    Task<int> BulkUpdateCategoryAsync(Guid fromCategoryId, Guid toCategoryId, CancellationToken cancellationToken = default);
}
