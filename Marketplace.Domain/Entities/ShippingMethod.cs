using Marketplace.Domain.Exceptions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;

public enum Name
{
    NovaPoshta,
    UkrPoshta,
    Courier,
    SelfPickup
}

public class ShippingMethod : IEntity
{
    public Guid Id { get; set; }
    public Money Price { get; set; }
    public uint EstimatedDays { get; set; }
    public Name Name { get; set; }

    private ShippingMethod() { }
    public ShippingMethod(
        Money price,
        uint estimatedDays,
        Name name
    )
    {
        ValidateCreation(price, estimatedDays, name);

        Id = Guid.NewGuid();
        Price = price;
        EstimatedDays = estimatedDays;
    }

    public ShippingMethod(
        decimal priceAmount,
        Currency priceCurrency,
        uint estimatedDays,
        Name name
    )
    {
        ValidateCreation(new Money(priceAmount, priceCurrency), estimatedDays, name);

        Price = new Money(priceAmount, priceCurrency);
        EstimatedDays = estimatedDays;
        Id = Guid.NewGuid();
    }

    public void Update(
        decimal? priceAmount = null,
        Currency? priceCurrency = null,
        uint? estimatedDays = null,
        Name? name = null
    )
    {
        if (priceAmount != null || priceCurrency != null)
        {
            UpdatePrice(
                new Money(
                    priceAmount ?? Price.Amount,
                    priceCurrency ?? Price.Currency));
        }

        if (estimatedDays != null) UpdateEstimatedDays(estimatedDays.Value);
        if (name != null) UpdateName((Name)name);
    }

    public void UpdateName(Name name)
    {
        Name = name;
    }

    public void UpdatePrice(Money price)
    {
        Price = price;
    }

    public void UpdateEstimatedDays(uint estimatedDays)
    {
        EstimatedDays = estimatedDays;
    }
    private void ValidateCreation(Money price, uint estimatedDays, Name name)
    {
        if (price.Amount <= 0) throw new DomainException("Ціна повинна бути більшою за 0.");
        if (estimatedDays == 0) throw new DomainException("Оцінка днів доставки не може бути нульовою.");
        if (string.IsNullOrWhiteSpace(name.ToString())) throw new DomainException("Ім'я способу доставки не може бути порожнім.");
    }

}
