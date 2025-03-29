using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Rating;

public record GetAllRatingQuery() : IRequest<List<RatingResponse>>;
