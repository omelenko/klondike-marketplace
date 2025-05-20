﻿using MediatR;

namespace Marketplace.Application.Commands.Coupon;

public record ApplyCouponCommand(
    Guid UserId,
    Guid OrderId,
    string CouponCode
) : IRequest<bool>;
