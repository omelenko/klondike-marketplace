using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record StoreProductImageCommand(
    Guid ProductId,
    string Image
) : IRequest<Guid>;
