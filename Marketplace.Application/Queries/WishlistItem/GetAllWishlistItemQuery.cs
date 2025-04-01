using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.WishlistItem;

public record GetAllWishlistItemQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : IRequest<PaginatedResponse<WishlistItemResponse>>;
