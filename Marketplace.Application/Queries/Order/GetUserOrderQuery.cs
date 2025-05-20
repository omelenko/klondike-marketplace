﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Order;

public record GetUserOrderQuery(Guid OrderId, Guid UserId) : IRequest<OrderResponse>;
