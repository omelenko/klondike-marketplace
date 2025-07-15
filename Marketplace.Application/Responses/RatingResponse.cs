namespace Marketplace.Application.Responses;

public class RatingResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductSlug { get; set; }
    public int Service { get; set; }
    public int DeliveryTime { get; set; }
    public int Accuracy { get; set; }
    public double AverageRating { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public RatingResponse() { }

    public RatingResponse(Guid id, Guid userId, string userName, string userEmail, Guid productId,
        string productName, string productSlug, int service, int deliveryTime, int accuracy,
        string comment, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        UserId = userId;
        UserName = userName;
        UserEmail = userEmail;
        ProductId = productId;
        ProductName = productName;
        ProductSlug = productSlug;
        Service = service;
        DeliveryTime = deliveryTime;
        Accuracy = accuracy;
        AverageRating = (service + deliveryTime + accuracy) / 3.0;
        Comment = comment;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}