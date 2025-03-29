using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public record DeleteOrderItemCommand(Guid Id) : IRequest<bool>;
