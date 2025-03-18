using MediatR;

namespace Marketplace.Application.Commands.Review;

public record StoreReviewCommand(
    Guid UserId,
    Guid ProductId,
    Guid RatingId,
    Guid ParentId,
    string Comment
) : IRequest<Guid>;

