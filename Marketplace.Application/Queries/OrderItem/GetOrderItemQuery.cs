using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.OrderItem;

public record GetOrderItemQuery(Guid Id) : IRequest<OrderItemResponse>;
