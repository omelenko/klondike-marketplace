using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Review;

public record GetReviewQuery(Guid Id) : IRequest<ReviewResponse>;
