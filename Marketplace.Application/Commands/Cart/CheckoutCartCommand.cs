﻿using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Cart;

public record CheckoutCartCommand(
    Guid UserId,
    Guid ShippingAddressId,
    Guid ShippingMethodId,
    PaymentMethod PaymentMethod = PaymentMethod.Card
) : IRequest<Guid>;
