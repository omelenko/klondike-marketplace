﻿using MediatR;

namespace Marketplace.Application.Commands.CartItem;

public record UpdateCartItemCommand(
    Guid Id,
    uint Quantity
) : IRequest<bool>;
