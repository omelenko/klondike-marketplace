using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public record UpdateOrderItemCommand(
    Guid Id,
    Guid? OrderId,
    Guid? ProductId,
    uint? Quantity,
    string? PriceCurrency,
    string? PriceAmount
) : IRequest<Unit>;