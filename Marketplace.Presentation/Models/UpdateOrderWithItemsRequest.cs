namespace Marketplace.Presentation.Models;

public class UpdateOrderWithItemsRequest
{
    public string? Status { get; set; }
    public string? PaymentStatus { get; set; }
    public string? ShippingAddress { get; set; }
    public string? TrackingNumber { get; set; }
    public string? ShippingMethod { get; set; }
    public string? Notes { get; set; }
    public List<UpdateOrderItemRequest>? Items { get; set; }
}

public class UpdateOrderItemRequest
{
    public Guid Id { get; set; }
    public int Quantity { get; set; }
    public decimal? PriceAmount { get; set; }
    public string? PriceCurrency { get; set; }
}
