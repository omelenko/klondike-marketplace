using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Favorite;

public record GetAllFavoriteQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    Guid? UserId = null
    ) : PaginatedQuery<FavoriteResponse>(Filter, OrderBy, Descending, Page, PageSize);
