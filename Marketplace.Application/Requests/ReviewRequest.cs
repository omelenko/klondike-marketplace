using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;
public record StoreReviewRequest(
    Guid UserId,
    Guid ProductId,
    Rating Rating,
    Guid ParentId,
    string Comment
);

public record UpdateReviewRequest(
    Rating? Rating,
    string? Comment
);

