﻿using MediatR;

namespace Marketplace.Application.Commands.Cart;

public record ClearCartCommand(Guid UserId) : IRequest<bool>;
