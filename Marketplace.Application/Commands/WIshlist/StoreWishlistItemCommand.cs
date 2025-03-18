namespace Marketplace.Application.Commands.WIshlist;

public record StoreWishlistItemCommand(
    Guid WishlistId,
    Guid ProductId
);
