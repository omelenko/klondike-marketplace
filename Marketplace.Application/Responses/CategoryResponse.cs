namespace Marketplace.Application.Responses;

public record CategoryResponse(
    Guid Id,
    string Name,
    string Slug,
    string Description,
    string Image,
    Guid ParentId,
    string MetaTitle,
    string MetaImage,
    string MetaDescription
    );

