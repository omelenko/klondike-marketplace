using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public record StoreWishlistItemCommand(
    Guid WishlistId,
    Guid ProductId
) : IRequest<Guid>;
