using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public record DeleteFavoriteCommand(Guid Id) : IRequest<bool>;
