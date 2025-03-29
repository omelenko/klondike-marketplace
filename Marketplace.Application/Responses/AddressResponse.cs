namespace Marketplace.Application.Responses;

public record AddressResponse(
    Guid Id,
    string Region,
    string City,
    string Street,
    string PostalCode
);
