﻿using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record UpdateSellerProductImageCommand(
    Guid ProductId,
    Guid ImageId,
    Guid SellerId,
    string? Image,
    int? Order
) : IRequest<bool>;
