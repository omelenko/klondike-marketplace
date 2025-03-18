using MediatR;

namespace Marketplace.Application.Commands.Review;

public record UpdateReviewCommand(
    Guid Id,
    Guid? RatingId,
    string? Comment
) : IRequest<Unit>;