using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Category;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Unit>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(command.Id);
        if (category == null)
            throw new InvalidOperationException($"Category with ID {command.Id} not found.");

        // Викликаємо метод Update із доменної моделі
        category.Update(
            name: command.Name,
            slug: command.Slug != null ? new Slug(command.Slug) : null,
            description: command.Description,
            image: command.Image != null ? new Url(command.Image) : null,
            parentId: command.ParentId,
            metaTitle: command.MetaTitle,
            metaDescription: command.MetaDescription,
            metaImage: command.MetaImage != null ? new Url(command.MetaImage) : null
        );

        await _categoryRepository.UpdateAsync(category);
        return Unit.Value;
    }
}

