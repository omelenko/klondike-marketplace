using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Favorite;

public record GetAllFavoriteQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : IRequest<PaginatedResponse<FavoriteResponse>>;
