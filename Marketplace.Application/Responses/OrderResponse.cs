using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public class OrderResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string TotalPriceCurrency { get; set; }
    public string TotalPriceAmount { get; set; }
    public OrderStatus Status { get; set; }
    public Guid ShippingAddressId { get; set; }
    public Guid ShippingMethodId { get; set; }
    public OrderResponse() { }
    public OrderResponse(Guid id, Guid customerId, string totalPriceCurrency, string totalPriceAmount, OrderStatus status, Guid shippingAddressId, Guid shippingMethodId)
    {
        Id = id;
        CustomerId = customerId;
        TotalPriceCurrency = totalPriceCurrency;
        TotalPriceAmount = totalPriceAmount;
        Status = status;
        ShippingAddressId = shippingAddressId;
        ShippingMethodId = shippingMethodId;
    }
}