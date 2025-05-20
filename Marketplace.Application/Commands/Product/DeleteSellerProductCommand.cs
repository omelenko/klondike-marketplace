﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record DeleteSellerProductCommand(
    Guid ProductId,
    Guid SellerId
) : IRequest<bool>;
