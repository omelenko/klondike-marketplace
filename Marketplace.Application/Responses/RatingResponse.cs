namespace Marketplace.Application.Responses;

public class RatingResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public int Service { get; set; }
    public int DeliveryTime { get; set; }
    public int Accuracy { get; set; }
    public double AverageRating { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public RatingResponse() { }

    public RatingResponse(Guid id, Guid userId, string userName, Guid productId, string productName,
        int service, int deliveryTime, int accuracy, string comment, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        UserId = userId;
        UserName = userName;
        ProductId = productId;
        ProductName = productName;
        Service = service;
        DeliveryTime = deliveryTime;
        Accuracy = accuracy;
        AverageRating = (service + deliveryTime + accuracy) / 3.0;
        Comment = comment;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }
}