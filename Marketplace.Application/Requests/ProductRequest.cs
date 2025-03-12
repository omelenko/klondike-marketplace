using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Requests;

public record StoreProductRequest(
    Guid CompanyId,
    string Name,
    string Slug,
    string Description,
    string PriceCurrency,
    string PriceAmount,
    uint Stock,
    Guid CategoryId,
    Dictionary<string, string>? Attributes,
    string MetaTitle,
    string MetaDescription,
    string MetaImage
);

public record UpdateProductRequest(
    string? Name,
    string? Slug,
    string? Description,
    string? PriceCurrency,
    string? PriceAmount,
    uint? Stock,
    Guid? CategoryId,
    Dictionary<string, string>? Attributes,
    ProductStatus? Status,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId,
    string? MetaTitle,
    string? MetaDescription,
    string? MetaImage
);

