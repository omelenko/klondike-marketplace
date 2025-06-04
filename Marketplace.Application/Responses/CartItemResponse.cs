namespace Marketplace.Application.Responses;

public class CartItemResponse
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductSlug { get; set; }
    public string ProductImage { get; set; }
    public uint ProductStock { get; set; }
    public uint Quantity { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public CartItemResponse() { }

    public CartItemResponse(
        Guid id,
        Guid cartId,
        Guid productId,
        string productName,
        string productSlug,
        string productImage,
        uint productStock,
        uint quantity,
        decimal price,
        string currency,
        decimal totalPrice,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        CartId = cartId;
        ProductId = productId;
        ProductName = productName;
        ProductSlug = productSlug;
        ProductImage = productImage;
        ProductStock = productStock;
        Quantity = quantity;
        Price = price;
        Currency = currency;
        TotalPrice = totalPrice;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}
