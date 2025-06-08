namespace Marketplace.Application.Responses;

public class WishlistResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public List<WishlistItemResponse> Items { get; set; } = new List<WishlistItemResponse>();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public WishlistResponse() { }

    public WishlistResponse(Guid id, Guid userId, List<WishlistItemResponse> items, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        UserId = userId;
        Items = items;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}