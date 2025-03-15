namespace Marketplace.Application.Requests;

public record StoreRatingRequest(
    Guid UserId,
    Guid ProductId,
    int Service,
    int DeliveryTime,
    int Accuracy,
    string? Comment
);

public record UpdateRatingRequest(
    Guid Id,
    int? Service,
    int? DeliveryTime,
    int? Accuracy,
    string? Comment
);
