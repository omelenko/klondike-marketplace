namespace Marketplace.Application.Requests;

public record StoreWishlistItemRequest(
    Guid WishlistId,
    Guid ProductId
);

public record UpdateWishlistItemRequest(
    Guid Id,
    Guid? WishlistId,
    Guid? ProductId
);
