namespace Marketplace.Application.Commands.WIshlist;

public record UpdateWishlistItemCommand(
    Guid Id,
    Guid? WishlistId,
    Guid? ProductId
);
