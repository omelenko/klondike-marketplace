using System.ComponentModel.DataAnnotations;

namespace Marketplace.Presentation.Models;

public class UpdateOrderRequest
{
    public string? Status { get; set; }
    public string? PaymentStatus { get; set; }
    public string? ShippingAddress { get; set; }
    public string? TrackingNumber { get; set; }
    public string? ShippingMethod { get; set; }
    public string? Notes { get; set; }
}
