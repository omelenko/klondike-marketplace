﻿using MediatR;

namespace Marketplace.Application.Commands.CartItem;

public record StoreCartItemCommand(
    Guid CartId,
    Guid ProductId,
    uint Quantity
) : IRequest<Guid>;
