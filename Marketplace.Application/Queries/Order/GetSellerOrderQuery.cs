﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Order;

public record GetSellerOrderQuery(
    Guid OrderId,
    Guid SellerId
) : IRequest<OrderResponse>;
