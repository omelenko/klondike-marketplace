using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.OrderCoupon;

public record GetOrderCouponQuery(Guid Id) : IRequest<OrderCouponResponse>;
