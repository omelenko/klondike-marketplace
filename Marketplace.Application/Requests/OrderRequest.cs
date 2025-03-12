using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Requests;

public record StoreOrderRequest(
    Guid CustomerId,
    string TotalPriceCurrency,
    string TotalPriceAmount,
    Guid ShippingAddressId,
    Guid ShippingMethodId
);

public record UpdateOrderRequest(
    //Guid Id,
    Guid? CustomerId,
    string? TotalPriceCurrency,
    string? TotalPriceAmount,
    OrderStatus? Status,
    Guid? ShippingAddressId,
    Guid? ShippingMethodId
);
