using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record UpdateProductImageOrderCommand(
    Guid ProductId,
    Guid ImageId,
    int Order
) : IRequest<bool>;
