﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Coupon;

public record ValidateCouponQuery(string Code) : IRequest<CouponValidationResponse>;
