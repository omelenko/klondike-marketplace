using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.ShippingMethod;

public record GetShippingMethodQuery(Guid Id) : IRequest<ShippingMethodResponse>;
