using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.Coupon;

public record StoreCouponCommand(
    string Code,
    double Discount,
    DiscountType DiscountType,
    uint? UsageLimit,
    DateTime? ExpiresAt
);
