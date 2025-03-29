using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.WishlistItem;

public record GetAllWishlistItemQuery() : IRequest<List<WishlistItemResponse>>;
