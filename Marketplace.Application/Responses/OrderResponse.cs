using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string TotalPriceCurrency,
    string TotalPriceAmount,
    OrderStatus Status,
    Guid ShippingAddressId,
    Guid ShippingMethodId
);