﻿using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetSellerProductQuery(
    Guid ProductId,
    Guid SellerId
) : IRequest<ProductResponse>;
