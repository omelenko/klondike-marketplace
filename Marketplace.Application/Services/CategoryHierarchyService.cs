using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Services;

public class CategoryHierarchyService : ICategoryHierarchyService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryHierarchyService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<string> GetCategoryHierarchyAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _categoryRepository.GetCategoryHierarchyAsync(categoryId, cancellationToken);
    }
}
