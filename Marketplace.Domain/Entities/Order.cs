using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}

public class Order : IEntity
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public User Customer { get; set; }
    public Money TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public Guid ShippingAddressId { get; set; }
    public Address ShippingAddress { get; set; }
    public Guid ShippingMethodId { get; set; }
    public ShippingMethod ShippingMethod { get; set; }
    public DateTime CreatedAt { get; set; }

    private Order() { } // Для EF Core

    public Order(
        Guid customerId,
        Money totalPrice,
        Guid shippingAddressId,
        Guid shippingMethodId
    )
    {
        ValidateCreation(customerId, shippingAddressId, shippingMethodId);

        Id = Guid.NewGuid();
        CustomerId = customerId;
        TotalPrice = totalPrice;
        ShippingAddressId = shippingAddressId;
        ShippingMethodId = shippingMethodId;
        CreatedAt = DateTime.Now;
    }

    public void Update(
        Currency? totalPriceCurrency = null,
        decimal? totalPriceAmount = null,
        Guid? shippingAddressId = null,
        Guid? shippingMethodId = null)
    {
        if (totalPriceCurrency != null || totalPriceAmount != null)
        {
            UpdateTotalPrice(new Money(
                totalPriceAmount ?? TotalPrice.Amount,
                totalPriceCurrency ?? TotalPrice.Currency
                ));
        }

        if (shippingAddressId != null) UpdateShippingAddressId(shippingAddressId.Value);

        if (shippingMethodId != null) UpdateShippingMethodId(shippingMethodId.Value);
    }

    public void UpdateTotalPrice(Money totalPrice)
    {
        TotalPrice = totalPrice ?? throw new ArgumentNullException(nameof(totalPrice));
    }

    public void UpdateShippingAddressId(Guid shippingAddressId)
    {
        if (shippingAddressId == Guid.Empty) throw new ArgumentNullException(nameof(shippingAddressId));
        ShippingAddressId = shippingAddressId;
    }

    public void UpdateShippingMethodId(Guid shippingMethodId)
    {
        if (shippingMethodId == Guid.Empty) throw new ArgumentNullException(nameof(shippingMethodId));
        ShippingMethodId = shippingMethodId;
    }

    private void ValidateCreation(
        Guid customerId,
        Guid shippingAddressId,
        Guid shippingMethodId
    )
    {
        if (customerId == Guid.Empty) throw new ArgumentNullException(nameof(customerId));
        if (shippingAddressId == Guid.Empty) throw new ArgumentNullException(nameof(shippingAddressId));
        if (shippingMethodId == Guid.Empty) throw new ArgumentNullException(nameof(shippingMethodId));
    }
}
