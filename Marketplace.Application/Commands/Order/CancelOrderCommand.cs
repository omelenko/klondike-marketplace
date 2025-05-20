﻿using MediatR;

namespace Marketplace.Application.Commands.Order;

public record CancelOrderCommand(Guid OrderId, Guid UserId) : IRequest<bool>;
