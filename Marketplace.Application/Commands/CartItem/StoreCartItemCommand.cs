﻿using MediatR;
using System.Collections.Generic;

namespace Marketplace.Application.Commands.CartItem;

public record StoreCartItemCommand(
    Guid CartId,
    Guid ProductId,
    uint Quantity,
    Dictionary<string, string> Attributes = null
) : IRequest<Guid>;
