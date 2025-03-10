namespace Marketplace.Application.Requests;
public record StoreCompanyRequest(
    string Name,
    string Slug,
    string ContactEmail,
    string Description,
    string ImageUrl,
    string ContactPhone,
    string AddressStreet,
    string AddressCity,
    string AddressCountry
);

public record UpdateCompanyRequest(
    string? Name,
    string? Slug,
    string? ContactEmail,
    string? Description,
    string? ImageUrl,
    string? ContactPhone,
    string? AddressStreet,
    string? AddressCity,
    string? AddressCountry
);
