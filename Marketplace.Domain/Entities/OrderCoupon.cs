namespace Marketplace.Domain.Entities;

public class OrderCoupon : IEntity
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; } // fk -> orders
    public Order Order { get; set; }
    public Guid CouponId { get; set; } // fk -> coupons
    public Coupon Coupon { get; set; }

    private OrderCoupon() { } // For EF Core

    public OrderCoupon(
        Guid orderId,
        Guid couponId
    )
    {
        ValidateCreation(orderId, couponId);

        Id = Guid.NewGuid();
        OrderId = orderId;
        CouponId = couponId;
    }

    private void ValidateCreation(Guid orderId, Guid couponId)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentNullException(nameof(orderId));
        if (couponId == Guid.Empty)
            throw new ArgumentNullException(nameof(couponId));
    }

    //public void Update(
    //    Guid? orderId = null,
    //    Guid? couponId = null
    //)
    //{
    //    if (orderId != null) UpdateOrderId(orderId.Value);
    //    if (couponId != null) UpdateCouponId(couponId.Value);
    //}

    //private void UpdateOrderId(Guid orderId)
    //{
    //    if (orderId == Guid.Empty) throw new ArgumentNullException(nameof(orderId));
    //    OrderId = orderId;
    //}

    //private void UpdateCouponId(Guid couponId)
    //{
    //    if (couponId == Guid.Empty) throw new ArgumentNullException(nameof(couponId));
    //    CouponId = couponId;
    //}
}
