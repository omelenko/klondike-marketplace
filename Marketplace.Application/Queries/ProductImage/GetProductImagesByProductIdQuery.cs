﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.ProductImage;

/// <summary>
/// Запит для отримання зображень продукту за ID продукту
/// </summary>
public record GetProductImagesByProductIdQuery(
    Guid ProductId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : PaginatedQuery<ProductImageResponse>(Filter, OrderBy, Descending, Page, PageSize);
