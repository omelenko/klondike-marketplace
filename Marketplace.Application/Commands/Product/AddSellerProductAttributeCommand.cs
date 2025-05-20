﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record AddSellerProductAttributeCommand(
    Guid ProductId,
    Guid SellerId,
    string Key,
    string Value
) : IRequest<bool>;
