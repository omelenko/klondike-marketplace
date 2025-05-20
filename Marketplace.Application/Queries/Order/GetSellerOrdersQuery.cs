﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Order;

public record GetSellerOrdersQuery(
    Guid SellerId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : PaginatedQuery<OrderResponse>(Filter, OrderBy, Descending, Page, PageSize);
