namespace Marketplace.Application.Requests;

public record StoreOrderCouponRequest(
    Guid OrderId,
    Guid CouponId
);

public record UpdateOrderCouponRequest(
    Guid Id,
    Guid? OrderId,
    Guid? CouponId
);

