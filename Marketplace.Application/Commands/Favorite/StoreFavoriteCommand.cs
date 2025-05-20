using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public record StoreFavoriteCommand(
    Guid UserId,
    Guid ProductId
) : IRequest<Guid>;
