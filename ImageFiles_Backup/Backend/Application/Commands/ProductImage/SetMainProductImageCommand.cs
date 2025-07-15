using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record SetMainProductImageCommand(
    Guid ProductId,
    Guid ImageId
) : IRequest<bool>;
