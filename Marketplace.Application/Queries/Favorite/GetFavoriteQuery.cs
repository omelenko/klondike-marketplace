using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Favorite;

public record GetFavoriteQuery(Guid Id) : IRequest<FavoriteResponse>;
