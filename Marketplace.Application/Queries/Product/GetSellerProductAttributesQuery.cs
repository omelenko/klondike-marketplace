﻿using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetSellerProductAttributesQuery(
    Guid ProductId,
    Guid SellerId
) : IRequest<Dictionary<string, string>>;
