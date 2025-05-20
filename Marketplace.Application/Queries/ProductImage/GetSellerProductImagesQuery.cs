﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.ProductImage;

public record GetSellerProductImagesQuery(
    Guid ProductId,
    Guid SellerId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : PaginatedQuery<ProductImageResponse>(Filter, OrderBy, Descending, Page, PageSize);
