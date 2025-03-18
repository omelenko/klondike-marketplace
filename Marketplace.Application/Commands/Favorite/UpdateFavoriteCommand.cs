using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public record UpdateFavoriteCommand(
    Guid Id,
    Guid? UserId,
    string? Region,
    string? City,
    string? Street,
    string? PostalCode
) : IRequest<Unit>;