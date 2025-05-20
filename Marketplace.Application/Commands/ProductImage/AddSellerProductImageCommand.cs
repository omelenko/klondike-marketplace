﻿using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record AddSellerProductImageCommand(
    Guid ProductId,
    Guid SellerId,
    string Image,
    int Order
) : IRequest<Guid>;
