using MediatR;

namespace Marketplace.Application.Commands.Product;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;
