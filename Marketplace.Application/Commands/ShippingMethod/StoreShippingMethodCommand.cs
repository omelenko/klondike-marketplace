using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public record StoreShippingMethodCommand(
    Currency PriceCurrency,
    decimal PriceAmount,
    uint EstimatedDays,
    Name Name
) : IRequest<Guid>;

