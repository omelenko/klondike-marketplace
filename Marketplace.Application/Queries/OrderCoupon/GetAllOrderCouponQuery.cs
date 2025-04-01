using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.OrderCoupon;

public record GetAllOrderCouponQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : IRequest<PaginatedResponse<OrderCouponResponse>>;
