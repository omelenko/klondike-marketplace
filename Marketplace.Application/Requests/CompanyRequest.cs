namespace Marketplace.Application.Requests;

public record StoreCompanyRequest(
    string Name,
    string Slug,
    string Description,
    string ImageUrl,
    string ContactEmail,
    string ContactPhone,
    string AddressRegion,
    string AddressStreet,
    string AddressCity,
    string AddressPostalCode,
    string MetaTitle,
    string MetaDescription,
    string MetaImage
);

public record UpdateCompanyRequest(
    Guid Id,
    string? Name,
    string? Slug,
    string? Description,
    string? ImageUrl,
    string? ContactEmail,
    string? ContactPhone,
    string? AddressRegion,
    string? AddressStreet,
    string? AddressCity,
    string? AddressPostalCode,
    string? MetaTitle,
    string? MetaDescription,
    string? MetaImage
);

