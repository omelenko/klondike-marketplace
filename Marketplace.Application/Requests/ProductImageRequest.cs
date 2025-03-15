namespace Marketplace.Application.Requests;

public record StoreProductImageRequest(
    Guid ProductId,
    string Image
);

public record UpdateProductImageRequest(
    Guid Id,
    string? Image
);
