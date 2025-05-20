using Marketplace.Domain.Exceptions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;

public class OrderItem : IEntity
{
    private uint _quantity;
    private Money _price;
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public uint Quantity
    {
        get => _quantity;
        set => UpdateQuantity(value);
    }
    public Money Price
    {
        get => _price;
        set => UpdatePrice(value);
    }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private OrderItem() { }

    public OrderItem(
        Guid orderId,
        Guid productId,
        uint quantity,
        Money price)
    {

        ValidateCreation(orderId, productId, quantity, price);

        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(
        uint? quantity = null,
        Currency? priceCurrency = null,
        decimal? priceAmount = null)
    {
        if (quantity != null) UpdateQuantity(quantity.Value);
        if (priceCurrency != null || priceAmount != null)
        {
            UpdatePrice(
                new Money(
                    priceAmount ?? Price.Amount,
                    priceCurrency ?? Price.Currency));
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateQuantity(uint quantity)
    {
        if (quantity == 0) throw new DomainException("Кількість повинна бути більшою за 0.");
        _quantity = quantity;
    }

    public void UpdatePrice(Money price)
    {
        if (price == null) throw new ArgumentNullException(nameof(price));
        if (price.Amount <= 0) throw new DomainException("Ціна повинна бути більшою за 0.");
        _price = price;
    }

    private void ValidateCreation(Guid orderId, Guid productId, uint quantity, Money price)
    {
        if (orderId == Guid.Empty) throw new ArgumentNullException(nameof(orderId));
        if (productId == Guid.Empty) throw new ArgumentNullException(nameof(productId));
        if (quantity == 0) throw new DomainException("Кількість повинна бути більшою за 0.");
        if (price == null) throw new ArgumentNullException(nameof(price));
    }
}
