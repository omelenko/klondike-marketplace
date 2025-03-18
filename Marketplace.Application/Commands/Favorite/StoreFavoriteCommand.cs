using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public record StoreFavoriteCommand(
    Guid UserId,
    string Region,
    string City,
    string Street,
    string PostalCode
) : IRequest<Guid>;
