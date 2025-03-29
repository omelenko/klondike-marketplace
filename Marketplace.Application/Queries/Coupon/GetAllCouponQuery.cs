using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Coupon;

public record GetAllCouponQuery() : IRequest<List<CouponResponse>>;
