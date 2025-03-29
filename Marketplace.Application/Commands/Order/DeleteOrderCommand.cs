using MediatR;

namespace Marketplace.Application.Commands.Order;

public record DeleteOrderCommand(Guid Id) : IRequest<bool>;
