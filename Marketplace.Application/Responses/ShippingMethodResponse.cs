using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public record ShippingMethodResponse(
    Guid Id,
    string PriceCurrency,
    string PriceAmount,
    uint EstimatedDays,
    Name Name
);