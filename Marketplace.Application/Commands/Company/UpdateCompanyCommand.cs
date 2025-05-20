using MediatR;

namespace Marketplace.Application.Commands.Company;

public record UpdateCompanyCommand(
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
) : IRequest<Unit>
{
    public bool? IsFeatured { get; init; }
};

