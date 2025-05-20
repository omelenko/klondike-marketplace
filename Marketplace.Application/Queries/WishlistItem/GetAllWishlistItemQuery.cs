using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.WishlistItem;

public record GetAllWishlistItemQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    Guid? WishlistId = null
    ) : PaginatedQuery<WishlistItemResponse>(Filter, OrderBy, Descending, Page, PageSize);
