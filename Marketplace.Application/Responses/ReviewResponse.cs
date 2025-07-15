namespace Marketplace.Application.Responses;

public class ReviewResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductSlug { get; set; }
    public Guid RatingId { get; set; }
    public double AverageRating { get; set; }
    public int ServiceRating { get; set; }
    public int DeliveryTimeRating { get; set; }
    public int AccuracyRating { get; set; }
    public Guid? ParentId { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ReviewResponse() { }

    public ReviewResponse(Guid id, Guid userId, string userName, string userEmail, Guid productId,
        string productName, string productSlug, Guid ratingId, double averageRating,
        int serviceRating, int deliveryTimeRating, int accuracyRating, Guid? parentId,
        string comment, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        UserId = userId;
        UserName = userName;
        UserEmail = userEmail;
        ProductId = productId;
        ProductName = productName;
        ProductSlug = productSlug;
        RatingId = ratingId;
        AverageRating = averageRating;
        ServiceRating = serviceRating;
        DeliveryTimeRating = deliveryTimeRating;
        AccuracyRating = accuracyRating;
        ParentId = parentId;
        Comment = comment;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}