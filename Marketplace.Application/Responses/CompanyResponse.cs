namespace Marketplace.Application.Responses;

public record CompanyResponse(
    Guid Id,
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

