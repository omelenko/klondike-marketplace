﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Product;

public record GetProductsByCompanySlugQuery(
    string Slug,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    string? Include = null
) : PaginatedQuery<ProductResponse>(Filter, OrderBy, Descending, Page, PageSize);
