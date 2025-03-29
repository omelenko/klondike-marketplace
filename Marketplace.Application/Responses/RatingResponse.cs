namespace Marketplace.Application.Responses;

public record RatingResponse(
    Guid Id,
    int Service,
    int DeliveryTime,
    int Accuracy,
    string Comment
);