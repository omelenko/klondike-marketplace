﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Rating;

public record GetUserRatingsQuery(
    Guid UserId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<RatingResponse>(Filter, OrderBy, Descending, Page, PageSize);
