using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public record StoreOrderItemCommand(
    Guid OrderId,
    Guid ProductId,
    uint Quantity,
    string PriceCurrency,
    string PriceAmount
) : IRequest<Guid>;

