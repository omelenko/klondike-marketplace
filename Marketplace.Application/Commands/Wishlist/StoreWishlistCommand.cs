using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public record StoreWishlistCommand(
    Guid UserId,
    string Name
) : IRequest<Guid>;

