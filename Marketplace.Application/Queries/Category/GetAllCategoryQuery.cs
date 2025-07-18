using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Category;

public record GetAllCategoryQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    Guid? ParentId = null,
    bool? RootOnly = null
    ) : PaginatedQuery<CategoryResponse>(Filter, OrderBy, Descending, Page, PageSize);
