using MediatR;

namespace Marketplace.Application.Commands.Review;

public record DeleteReviewCommand(Guid Id) : IRequest<bool>;
