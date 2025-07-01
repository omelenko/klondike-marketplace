namespace Marketplace.Application.Responses;

public class OrderItemResponse
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public uint Quantity { get; set; }
    public string PriceCurrency { get; set; }
    public string PriceAmount { get; set; }

    // Product information
    public string? ProductName { get; set; }
    public string? ProductImage { get; set; }
    public string? ProductSlug { get; set; }

    public OrderItemResponse() { }
    public OrderItemResponse(Guid id, Guid orderId, Guid productId, uint quantity, string priceCurrency, string priceAmount,
        string? productName = null, string? productImage = null, string? productSlug = null)
    {
        Id = id;
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        PriceCurrency = priceCurrency;
        PriceAmount = priceAmount;
        ProductName = productName;
        ProductImage = productImage;
        ProductSlug = productSlug;
    }
}