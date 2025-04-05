namespace Marketplace.Application.Responses;

public class OrderCouponResponse
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid CouponId { get; set; }
    public OrderCouponResponse() { }
    public OrderCouponResponse(Guid id, Guid orderId, Guid couponId)
    {
        Id = id;
        OrderId = orderId;
        CouponId = couponId;
    }
}