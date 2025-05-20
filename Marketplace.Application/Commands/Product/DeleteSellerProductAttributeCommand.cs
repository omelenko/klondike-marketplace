﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record DeleteSellerProductAttributeCommand(
    Guid ProductId,
    Guid SellerId,
    string Key
) : IRequest<bool>;
