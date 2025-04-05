namespace Marketplace.Application.Responses;

public class RatingResponse
{
    public Guid Id { get; set; }
    public int Service { get; set; }
    public int DeliveryTime { get; set; }
    public int Accuracy { get; set; }
    public string Comment { get; set; }
    public RatingResponse() { }
    public RatingResponse(Guid id, int service, int deliveryTime, int accuracy, string comment)
    {
        Id = id;
        Service = service;
        DeliveryTime = deliveryTime;
        Accuracy = accuracy;
        Comment = comment;
    }
}