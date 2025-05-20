namespace Marketplace.Domain.Entities;

public enum DiscountType
{
    Percentage,
    Fixed
}

public class Coupon : IEntity
{
    private string _code;
    private double _discount;
    private DiscountType _discountType;
    private uint? _usageLimit;
    private DateTime? _expiresAt;
    public Guid Id { get; set; }
    public string Code
    {
        get => _code;
        set => UpdateCode(value);
    }
    public double Discount
    {
        get => _discount;
        set => UpdateDiscount(value);
    }
    public DiscountType DiscountType
    {
        get => _discountType;
        set => UpdateDiscountType(value);
    }
    public uint? UsageLimit
    {
        get => _usageLimit;
        set => UpdateUsageLimit(value);
    }
    public DateTime? ExpiresAt
    {
        get => _expiresAt;
        set => UpdateExpiration(value);
    }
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
        if (usageLimit.HasValue) UpdateUsageLimit(usageLimit.Value);
        if (expiresAt.HasValue) UpdateExpiration(expiresAt.Value);
        UpdatedAt = DateTime.UtcNow;
    }

    private void UpdateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentNullException(nameof(code), "Код купона не може бути порожнім.");
        _code = code;
    }

    private void UpdateDiscount(double discount)
    {
        if (discount <= 0) throw new ArgumentException("Знижка повинна бути більшою за 0.", nameof(discount));
        _discount = discount;
    }

    private void UpdateDiscountType(DiscountType discountType)
    {
        _discountType = discountType;
    }

    public void UpdateUsageLimit(uint? usageLimit)
    {
        _usageLimit = usageLimit;
    }

    public void UpdateExpiration(DateTime? expiresAt)
    {
        if (expiresAt.HasValue && expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Дата закінчення повинна бути в майбутньому.", nameof(expiresAt));
        _expiresAt = expiresAt;
    }

    private void ValidateCreation(string code, double discount)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentNullException(nameof(code), "Код купона не може бути порожнім.");
        if (discount <= 0) throw new ArgumentException("Знижка повинна бути більшою за 0.", nameof(discount));
    }
}