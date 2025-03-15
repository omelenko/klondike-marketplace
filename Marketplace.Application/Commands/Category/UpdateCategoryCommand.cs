using MediatR;

namespace Marketplace.Application.Commands.Category;

public record UpdateCategoryCommand(
    Guid Id,
    string? Name,
    string? Slug,
    string? Description,
    string? Image,
    Guid? ParentId,
    string? MetaTitle,
    string? MetaImage,
    string? MetaDescription
    ) : IRequest<Unit>;

