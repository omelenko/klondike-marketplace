﻿using MediatR;

namespace Marketplace.Application.Commands.CartItem;

public record DeleteCartItemCommand(Guid Id) : IRequest<bool>;
