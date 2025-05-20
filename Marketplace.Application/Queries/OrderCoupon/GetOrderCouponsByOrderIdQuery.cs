﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.OrderCoupon;

public record GetOrderCouponsByOrderIdQuery(
    Guid OrderId,
    Guid UserId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<OrderCouponResponse>(Filter, OrderBy, Descending, Page, PageSize);
