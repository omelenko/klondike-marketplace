using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public record StoreWishlistCommand(
    Guid UserId,
    string Name
) : IRequest<Guid>;

