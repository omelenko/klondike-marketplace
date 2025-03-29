using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Wishlist;

public record GetWishlistQuery(Guid Id) : IRequest<WishlistResponse>;
