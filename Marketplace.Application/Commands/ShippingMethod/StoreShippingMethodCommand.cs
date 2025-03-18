using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public record StoreShippingMethodCommand(
    string PriceCurrency,
    string PriceAmount,
    uint EstimatedDays
) : IRequest<Guid>;

