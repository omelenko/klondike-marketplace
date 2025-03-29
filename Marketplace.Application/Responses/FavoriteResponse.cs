namespace Marketplace.Application.Responses;

public record FavoriteResponse(
    Guid Id,
    Guid UserId,
    string Region,
    string City,
    string Street,
    string PostalCode
);