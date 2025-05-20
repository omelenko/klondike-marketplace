﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record UpdateSellerProductAttributeCommand(
    Guid ProductId,
    Guid SellerId,
    string Key,
    string Value
) : IRequest<bool>;
