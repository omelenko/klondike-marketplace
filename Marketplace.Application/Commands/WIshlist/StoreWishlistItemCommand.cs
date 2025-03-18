using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public record StoreWishlistItemCommand(
    Guid WishlistId,
    Guid ProductId
) : IRequest<Guid>;
