namespace Marketplace.Domain.Entities;

public enum DiscountType
{
    Percentage,
    Fixed
}

public class Coupon : IEntity
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public double Discount { get; set; }
    public DiscountType DiscountType { get; set; }
    public uint? UsageLimit { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Coupon() { } // Для EF Core

    public Coupon(
        string code,
        double discount,
        DiscountType discountType,
        uint? usageLimit = null,
        DateTime? expiresAt = null)
    {
        ValidateCreation(code, discount);

        Id = Guid.NewGuid();
        Code = code;
        Discount = discount;
        DiscountType = discountType;
        UsageLimit = usageLimit;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(
        string? code = null,
        double? discount = null,
        DiscountType? discountType = null,
        uint? usageLimit = null,
        DateTime? expiresAt = null)
    {
        if (code != null) UpdateCode(code);
        if (discount.HasValue) UpdateDiscount(discount.Value);
        if (discountType.HasValue) UpdateDiscountType(discountType.Value);
        if (usageLimit.HasValue) SetUsageLimit(usageLimit.Value);
        if (expiresAt.HasValue) SetExpiration(expiresAt.Value);
        UpdatedAt = DateTime.UtcNow;
    }

    private void UpdateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentNullException(nameof(code), "Код купона не може бути порожнім.");
        Code = code;
    }

    private void UpdateDiscount(double discount)
    {
        if (discount <= 0) throw new ArgumentException("Знижка повинна бути більшою за 0.", nameof(discount));
        Discount = discount;
    }

    private void UpdateDiscountType(DiscountType discountType)
    {
        DiscountType = discountType;
    }

    public void SetUsageLimit(uint usageLimit)
    {
        UsageLimit = usageLimit;
    }

    public void SetExpiration(DateTime expiresAt)
    {
        if (expiresAt <= DateTime.UtcNow) throw new ArgumentException("Дата закінчення повинна бути в майбутньому.", nameof(expiresAt));
        ExpiresAt = expiresAt;
    }

    private void ValidateCreation(string code, double discount)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentNullException(nameof(code), "Код купона не може бути порожнім.");
        if (discount <= 0) throw new ArgumentException("Знижка повинна бути більшою за 0.", nameof(discount));
    }
}