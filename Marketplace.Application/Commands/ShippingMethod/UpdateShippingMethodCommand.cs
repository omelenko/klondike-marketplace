using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.ShippingMethod;

public record UpdateShippingMethodCommand(
    Guid Id,
    string? PriceCurrency,
    string? PriceAmount,
    uint? EstimatedDays,
    Name? Name
);

