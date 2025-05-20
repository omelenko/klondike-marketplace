﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Category;

public record GetSubcategoriesQuery(
    Guid ParentId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    string? Include = null
) : PaginatedQuery<CategoryResponse>(Filter, OrderBy, Descending, Page, PageSize);
