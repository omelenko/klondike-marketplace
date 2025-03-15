using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;

public enum DiscountType
{
    Percentage,
    Fixed
}
public class Coupon : IEntity
{
    //TODO: з обмеженням лише для "авто товарів"
    public Guid Id { get; private set; }
    public string Code { get; private set; }
    public double Discount { get; private set; }
    public DiscountType DiscountType { get; private set; }
    public uint? UsageLimit { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Coupon() { }
    public Coupon(
        string code, 
        double discount
        )
    {

        //validation

        Id = Guid.NewGuid();
        Code = code;
        Discount = discount;
        UsageLimit = null;
        ExpiresAt = null;
        CreatedAt = DateTime.Now;
        UpdatedAt = null;
    }

    public void SetUsageLimit(uint usageLimit)
    {
        UsageLimit = usageLimit;
    }
    public void SetExpiration(DateTime expiresAt)
    {
        ExpiresAt = expiresAt;
    }
}
