﻿using MediatR;

namespace Marketplace.Application.Commands.ProductImage;

public record DeleteSellerProductImageCommand(
    Guid ProductId,
    Guid ImageId,
    Guid SellerId
) : IRequest<bool>;
