﻿using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public record UpdateSellerProductCommand(
    Guid ProductId,
    Guid SellerId,
    string? Name,
    string? Slug,
    string? Description,
    string? PriceCurrency,
    decimal? PriceAmount,
    uint? Stock,
    uint? Sales,
    Guid? CategoryId,
    Dictionary<string, string>? Attributes,
    string? MetaTitle,
    string? MetaDescription,
    string? MetaImage
) : IRequest<bool>;
