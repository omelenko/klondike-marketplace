using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Queries.Product;

public record GetAllProductQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    ProductStatus? Status = null,
    Guid? CategoryId = null,
    string? Stock = null
    ) : PaginatedQuery<ProductResponse>(Filter, OrderBy, Descending, Page, PageSize);
