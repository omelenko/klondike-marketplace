using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public class ShippingMethodResponse
{
    public Guid Id { get; set; }
    public string PriceCurrency { get; set; }
    public string PriceAmount { get; set; }
    public uint EstimatedDays { get; set; }
    public Name Name { get; set; }
    public ShippingMethodResponse() { }
    public ShippingMethodResponse(Guid id, string priceCurrency, string priceAmount, uint estimatedDays, Name name)
    {
        Id = id;
        PriceCurrency = priceCurrency;
        PriceAmount = priceAmount;
        EstimatedDays = estimatedDays;
        Name = name;
    }
}