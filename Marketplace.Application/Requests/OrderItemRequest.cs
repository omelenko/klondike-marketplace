using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Requests;

public record StoreOrderItemRequest(
    Guid OrderId,
    Guid ProductId,
    uint Quantity,
    string PriceCurrency,
    string PriceAmount
);

public record UpdateOrderItemRequest(
    Guid? OrderId,
    Guid? ProductId,
    uint? Quantity,
    string? PriceCurrency,
    string? PriceAmount
);

