using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Product;

public record GetProductsByCategoryQuery(
    Guid CategoryId,
    string? Filter = null,
    string? OrderBy = null,
    string? Status = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : PaginatedQuery<ProductResponse>(Filter, OrderBy, Descending, Page, PageSize);