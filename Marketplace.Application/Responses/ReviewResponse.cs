namespace Marketplace.Application.Responses;

public record ReviewResponse(
    Guid Id,
    Guid RatingId,
    string Comment
);