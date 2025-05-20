﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Product;

public record GetProductsByCompanyQuery(
    Guid CompanyId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : PaginatedQuery<ProductResponse>(Filter, OrderBy, Descending, Page, PageSize);
