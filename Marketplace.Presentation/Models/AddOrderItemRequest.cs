using System.ComponentModel.DataAnnotations;

namespace Marketplace.Presentation.Models;

public class AddOrderItemRequest
{
    [Required]
    public Guid ProductId { get; set; }
    
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public int Quantity { get; set; }
    
    [Required]
    public decimal PriceAmount { get; set; }
    
    [Required]
    public string PriceCurrency { get; set; } = "UAH";
}
