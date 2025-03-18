using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public record UpdateShippingMethodCommand(
    Guid Id,
    string? PriceCurrency,
    string? PriceAmount,
    uint? EstimatedDays,
    Name? Name
) : IRequest<Unit>;