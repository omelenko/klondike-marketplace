using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Order;

public record GetOrderQuery(Guid Id) : IRequest<OrderResponse>;
