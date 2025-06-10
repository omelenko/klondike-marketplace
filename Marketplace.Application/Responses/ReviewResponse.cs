namespace Marketplace.Application.Responses;

public class ReviewResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public Guid RatingId { get; set; }
    public Guid? ParentId { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ReviewResponse() { }

    public ReviewResponse(Guid id, Guid userId, string userName, Guid productId, string productName,
        Guid ratingId, Guid? parentId, string comment, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        UserId = userId;
        UserName = userName;
        ProductId = productId;
        ProductName = productName;
        RatingId = ratingId;
        ParentId = parentId;
        Comment = comment;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}