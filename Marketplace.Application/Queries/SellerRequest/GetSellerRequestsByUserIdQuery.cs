﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.SellerRequest;

public record GetSellerRequestsByUserIdQuery(
    Guid UserId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<SellerRequestResponse>(Filter, OrderBy, Descending, Page, PageSize);
