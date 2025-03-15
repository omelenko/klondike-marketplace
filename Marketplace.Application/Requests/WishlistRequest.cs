namespace Marketplace.Application.Requests;

public record StoreWishlistRequest(
    Guid UserId,
    string Name
);

public record UpdateWishlistRequest(
    Guid Id,
    string? Name
);

