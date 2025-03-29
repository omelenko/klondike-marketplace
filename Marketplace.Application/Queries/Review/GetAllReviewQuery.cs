using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Review;

public record GetAllReviewQuery() : IRequest<List<ReviewResponse>>;
