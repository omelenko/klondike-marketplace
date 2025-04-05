namespace Marketplace.Application.Responses;

public class WishlistItemResponse
{
    public Guid Id { get; set; }
    public Guid WishlistId { get; set; }
    public Guid ProductId { get; set; }
    public WishlistItemResponse() { }
    public WishlistItemResponse(Guid id, Guid wishlistId, Guid productId)
    {
        Id = id;
        WishlistId = wishlistId;
        ProductId = productId;
    }
}