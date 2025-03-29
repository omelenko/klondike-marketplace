using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record DeleteProductImageCommand(Guid Id) : IRequest<bool>;
