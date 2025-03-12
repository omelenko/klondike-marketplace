namespace Marketplace.Application.Requests;

public record StoreCategoryRequest(
    string Name,
    string Slug,
    string Description,
    string? Image,
    Guid? ParentId,
    string MetaTitle,
    string MetaImage,
    string MetaDescription
    );

public record UpdateCategoryRequest(
    string? Name,
    string? Slug,
    string? Description,
    string? Image,
    //Guid? ParentId,
    string? MetaTitle,
    string? MetaImage,
    string? MetaDescription
    );
