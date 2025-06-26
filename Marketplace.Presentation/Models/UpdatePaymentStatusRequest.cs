using System.Text.Json.Serialization;

namespace Marketplace.Presentation.Models;

public class UpdatePaymentStatusRequest
{
    [JsonPropertyName("paymentStatus")]
    public string PaymentStatus { get; set; } = string.Empty;
}
