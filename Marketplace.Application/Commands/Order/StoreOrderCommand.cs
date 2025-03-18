using MediatR;

namespace Marketplace.Application.Commands.Order;

public record StoreOrderCommand(
    Guid CustomerId,
    string TotalPriceCurrency,
    string TotalPriceAmount,
    Guid ShippingAddressId,
    Guid ShippingMethodId
) : IRequest<Guid>;
