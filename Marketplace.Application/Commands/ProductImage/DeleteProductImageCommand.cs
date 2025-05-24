using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record DeleteProductImageCommand(
    Guid productId,
    Guid imageId
) : IRequest<bool>;
