using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public record UpdateOrderCommand(
    Guid Id,
    Guid? CustomerId,
    string? TotalPriceCurrency,
    string? TotalPriceAmount,
    OrderStatus? Status,
    Guid? ShippingAddressId,
    Guid? ShippingMethodId
) : IRequest<Unit>;