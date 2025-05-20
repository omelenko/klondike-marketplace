namespace Marketplace.Application.Responses;

public class WishlistResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public WishlistResponse() { }

    public WishlistResponse(Guid id, Guid userId, string name, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        UserId = userId;
        Name = name;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}