namespace Marketplace.Application.Responses;

public class WishlistItemResponse
{
    public Guid Id { get; set; }
    public Guid WishlistId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductSlug { get; set; }
    public string ProductImage { get; set; }
    public uint ProductStock { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public WishlistItemResponse() { }

    public WishlistItemResponse(
        Guid id,
        Guid cartId,
        Guid productId,
        string productName,
        string productSlug,
        string productImage,
        uint productStock,
        decimal price,
        string currency,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        WishlistId = cartId;
        ProductId = productId;
        ProductName = productName;
        ProductSlug = productSlug;
        ProductImage = productImage;
        ProductStock = productStock;
        Price = price;
        Currency = currency;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}
