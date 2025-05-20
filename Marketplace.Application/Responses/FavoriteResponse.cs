namespace Marketplace.Application.Responses;

public class FavoriteResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductSlug { get; set; }
    public string ProductImage { get; set; }
    public string ProductPrice { get; set; }
    public DateTime CreatedAt { get; set; }

    public FavoriteResponse() { }

    public FavoriteResponse(
        Guid id,
        Guid userId,
        Guid productId,
        string productName,
        string productSlug,
        string productImage,
        string productPrice,
        DateTime createdAt)
    {
        Id = id;
        UserId = userId;
        ProductId = productId;
        ProductName = productName;
        ProductSlug = productSlug;
        ProductImage = productImage;
        ProductPrice = productPrice;
        CreatedAt = createdAt;
    }
}