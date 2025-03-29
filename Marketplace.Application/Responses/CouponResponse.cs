using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public record CouponResponse(
    Guid Id,
    string Code,
    double Discount,
    DiscountType DiscountType,
    uint UsageLimit,
    DateTime ExpiresAt
);
