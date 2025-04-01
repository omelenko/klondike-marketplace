using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Coupon;

public record GetAllCouponQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : IRequest<PaginatedResponse<CouponResponse>>;
