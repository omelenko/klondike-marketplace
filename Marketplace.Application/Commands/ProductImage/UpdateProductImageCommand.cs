namespace Marketplace.Application.Commands.ProductImage;

public record UpdateProductImageCommand(
    Guid Id,
    string? Image
);
