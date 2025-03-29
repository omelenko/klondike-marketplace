using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.OrderCoupon;

public record GetAllOrderCouponQuery() : IRequest<List<OrderCouponResponse>>;
