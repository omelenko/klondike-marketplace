using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.Coupon;

public record UpdateCouponCommand(
    Guid Id,
    string? Code,
    double? Discount,
    DiscountType? DiscountType,
    uint? UsageLimit,
    DateTime? ExpiresAt
);
