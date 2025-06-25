using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Marketplace.Presentation.Models;

public class UpdateOrderStatusRequest
{
    [Required]
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}
