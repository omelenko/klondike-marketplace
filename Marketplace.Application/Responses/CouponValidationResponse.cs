﻿using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public class CouponValidationResponse
{
    public bool IsValid { get; set; }
    public string Message { get; set; }
    public CouponResponse Coupon { get; set; }

    public CouponValidationResponse(bool isValid, string message, CouponResponse coupon = null)
    {
        IsValid = isValid;
        Message = message;
        Coupon = coupon;
    }
}
