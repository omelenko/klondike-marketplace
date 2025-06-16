namespace Marketplace.Application.Responses;

public class ProductImageResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string Image { get; set; }
    public string ImageUrl => Image; // Alias for backward compatibility
    public int Order { get; set; }
    public bool IsMain { get; set; }
    public string? AltText { get; set; }
    public DateTime CreatedAt { get; set; }

    public ProductImageResponse() { }

    public ProductImageResponse(Guid id, Guid productId, string image)
    {
        Id = id;
        ProductId = productId;
        Image = image;
    }

    public ProductImageResponse(Guid id, Guid productId, string image, int order, bool isMain, string? altText, DateTime createdAt)
    {
        Id = id;
        ProductId = productId;
        Image = image;
        Order = order;
        IsMain = isMain;
        AltText = altText;
        CreatedAt = createdAt;
    }
}