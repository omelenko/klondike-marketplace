namespace Marketplace.Application.Responses;

public record WishlistItemResponse(
    Guid Id,
    Guid WishlistId,
    Guid ProductId
);