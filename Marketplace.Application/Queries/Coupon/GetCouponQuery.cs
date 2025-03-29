using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Coupon;

public record GetCouponQuery(Guid Id) : IRequest<CouponResponse>;
