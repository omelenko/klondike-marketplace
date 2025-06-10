using System.ComponentModel.DataAnnotations;

namespace Marketplace.Presentation.Models;

public class AddOrderNoteRequest
{
    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Note { get; set; } = string.Empty;
}
