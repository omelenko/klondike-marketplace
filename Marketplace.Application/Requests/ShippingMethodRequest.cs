using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;

public record StoreShippingMethodRequest(
    string PriceCurrency,
    string PriceAmount,
    uint EstimatedDays
);

public record UpdateShippingMethodRequest(
    Guid Id,
    string? PriceCurrency,
    string? PriceAmount,
    uint? EstimatedDays,
    Name? Name
);

