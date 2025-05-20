using MediatR;

namespace Marketplace.Application.Commands.Category;

public record StoreCategoryCommand(
    string Name,
    string Slug,
    string Description,
    string? Image,
    string MetaTitle,
    string? MetaImage,
    string MetaDescription,
    Guid? ParentId = null
    ) : IRequest<Guid>;

