﻿using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.ProductImage;

public record GetProductImagesQuery(
    Guid ProductId
) : IRequest<List<ProductImageResponse>>;
