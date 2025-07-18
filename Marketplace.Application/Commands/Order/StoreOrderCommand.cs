using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public record StoreOrderCommand(
    Guid CustomerId,
    Currency TotalPriceCurrency,
    decimal TotalPriceAmount,
    Guid ShippingAddressId,
    Guid ShippingMethodId,
    PaymentMethod PaymentMethod = PaymentMethod.Card
) : IRequest<Guid>;
