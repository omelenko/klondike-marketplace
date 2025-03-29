namespace Marketplace.Application.Responses;

public record OrderItemResponse(
    Guid Id,
    Guid OrderId,
    Guid ProductId,
    uint Quantity,
    string PriceCurrency,
    string PriceAmount
);