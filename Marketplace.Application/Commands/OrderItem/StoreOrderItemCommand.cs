using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public record StoreOrderItemCommand(
    Guid OrderId,
    Guid ProductId,
    uint Quantity,
    Currency PriceCurrency,
    decimal PriceAmount
) : IRequest<Guid>;

