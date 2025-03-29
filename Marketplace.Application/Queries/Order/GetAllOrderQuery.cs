using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Order;

public record GetAllOrderQuery() : IRequest<List<OrderResponse>>;
