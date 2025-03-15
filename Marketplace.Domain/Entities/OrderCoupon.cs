using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class OrderCoupon : IEntity
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; } // fk -> orders
    public Order Order { get; private set; }
    public Guid CouponId { get; private set; } // fk -> coupons
    public Coupon Coupon { get; private set; }

    private OrderCoupon() { }
    public OrderCoupon(
        Guid orderId, 
        Guid couponId
        )
    {
        if (orderId == Guid.Empty)
            throw new ArgumentNullException(nameof(orderId));
        if (couponId == Guid.Empty)
            throw new ArgumentNullException(nameof(couponId));
        //validation?

        Id = Guid.NewGuid();
        OrderId = orderId;
        CouponId = couponId;
    }
}
