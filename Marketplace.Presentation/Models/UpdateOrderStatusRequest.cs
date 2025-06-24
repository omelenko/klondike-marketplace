using System.ComponentModel.DataAnnotations;

namespace Marketplace.Presentation.Models;

public class UpdateOrderStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
