﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Payment;

public record GetPaymentsByUserIdQuery(
    Guid UserId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<PaymentResponse>(Filter, OrderBy, Descending, Page, PageSize);
