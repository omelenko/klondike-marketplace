﻿using MediatR;
using System.Collections.Generic;

namespace Marketplace.Application.Commands.CartItem;

public record UpdateCartItemCommand(
    Guid Id,
    uint Quantity,
    Dictionary<string, string> Attributes = null
) : IRequest<bool>;
