using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Requests;

public record StoreFavoriteRequest(
    Guid UserId,
    string Region,
    string City,
    string Street,
    string PostalCode
);

public record UpdateFavoriteRequest(
    //Guid Id,
    Guid? UserId,
    string? Region,
    string? City,
    string? Street,
    string? PostalCode
);