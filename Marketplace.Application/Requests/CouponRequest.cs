using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;

public record StoreCouponRequest(
    string Code,
    double Discount,
    DiscountType DiscountType,
    uint? UsageLimit,
    DateTime? ExpiresAt
);

public record UpdateCouponRequest(
    //Guid Id,
    string? Code,
    double? Discount,
    DiscountType? DiscountType,
    uint? UsageLimit,
    DateTime? ExpiresAt
);
