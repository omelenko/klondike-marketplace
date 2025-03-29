using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Rating;

public record GetRatingQuery(Guid Id) : IRequest<RatingResponse>;
