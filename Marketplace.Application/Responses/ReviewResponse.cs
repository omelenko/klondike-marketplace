namespace Marketplace.Application.Responses;

public class ReviewResponse
{
    public Guid Id { get; set; }
    public Guid RatingId { get; set; }
    public string Comment { get; set; }
    public ReviewResponse() { }
    public ReviewResponse(Guid id, Guid ratingId, string comment)
    {
        Id = id;
        RatingId = ratingId;
        Comment = comment;
    }
}