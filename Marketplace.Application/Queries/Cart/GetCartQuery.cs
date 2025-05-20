﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Cart;

public record GetCartQuery(Guid UserId) : IRequest<CartResponse>;
