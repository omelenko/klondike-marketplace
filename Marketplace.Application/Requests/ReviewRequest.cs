using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;
public record StoreReviewRequest(
    Guid UserId,
    Guid ProductId,
    Guid RatingId,
    Guid ParentId,
    string Comment
);

public record UpdateReviewRequest(
    Guid? RatingId,
    string? Comment
);

