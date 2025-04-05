using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public class CouponResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public double Discount { get; set; }
    public DiscountType DiscountType { get; set; }
    public uint UsageLimit { get; set; }
    public DateTime ExpiresAt { get; set; }

    public CouponResponse() { }
    public CouponResponse(Guid id, string code, double discount, DiscountType discountType, uint usageLimit, DateTime expiresAt)
    {
        Id = id;
        Code = code;
        Discount = discount;
        DiscountType = discountType;
        UsageLimit = usageLimit;
        ExpiresAt = expiresAt;
    }
}
