using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.WishlistItem;

public record GetWishlistItemQuery(Guid Id) : IRequest<WishlistItemResponse>;
