using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public record UpdateWishlistItemCommand(
    Guid Id,
    Guid? WishlistId,
    Guid? ProductId
) : IRequest<Unit>;