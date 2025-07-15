using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record UpdateProductImageAltTextCommand(
    Guid ProductId,
    Guid ImageId,
    string AltText
) : IRequest<bool>;
