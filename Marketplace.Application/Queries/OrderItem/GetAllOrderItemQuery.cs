using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.OrderItem;

public record GetAllOrderItemQuery() : IRequest<List<OrderItemResponse>>;
