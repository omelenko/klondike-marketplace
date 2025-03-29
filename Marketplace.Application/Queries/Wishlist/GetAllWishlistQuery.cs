using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Wishlist;

public record GetAllWishlistQuery() : IRequest<List<WishlistResponse>>;
