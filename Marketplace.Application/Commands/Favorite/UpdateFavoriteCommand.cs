using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public record UpdateFavoriteCommand(
    Guid Id,
    Guid? UserId,
    Guid? ProductId
) : IRequest<Unit>;