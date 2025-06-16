namespace Marketplace.Application.Services;

public interface ICategoryHierarchyService
{
    Task<string> GetCategoryHierarchyAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
