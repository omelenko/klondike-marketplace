﻿using MediatR;

namespace Marketplace.Application.Commands.Cart;

public record CheckoutCartCommand(
    Guid UserId,
    Guid ShippingAddressId,
    Guid ShippingMethodId
) : IRequest<Guid>;
