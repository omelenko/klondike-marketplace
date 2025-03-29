namespace Marketplace.Application.Responses;

public record OrderCouponResponse(
    Guid Id,
    Guid OrderId,
    Guid CouponId
);