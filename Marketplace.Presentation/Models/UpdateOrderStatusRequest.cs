using Marketplace.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Marketplace.Presentation.Models;

public class UpdateOrderStatusRequest
{
    [Required]
    public OrderStatus Status { get; set; }
}
