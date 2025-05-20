using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Wishlist;

public record GetAllWishlistQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    Guid? UserId = null
    ) : PaginatedQuery<WishlistResponse>(Filter, OrderBy, Descending, Page, PageSize);
