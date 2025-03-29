using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Favorite;

public record GetAllFavoriteQuery() : IRequest<List<FavoriteResponse>>;
