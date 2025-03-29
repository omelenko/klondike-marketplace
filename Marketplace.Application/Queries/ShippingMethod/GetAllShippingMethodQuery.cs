using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.ShippingMethod;

public record GetAllShippingMethodQuery() : IRequest<List<ShippingMethodResponse>>;
