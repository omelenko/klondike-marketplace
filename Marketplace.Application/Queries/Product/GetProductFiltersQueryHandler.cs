using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public class GetProductFiltersQueryHandler : IRequestHandler<GetProductFiltersQuery, Dictionary<string, Dictionary<string, int>>>
{
    private readonly IProductRepository _repository;
    private readonly ICategoryRepository _categoryRepository;

    public GetProductFiltersQueryHandler(
        IProductRepository repository,
        ICategoryRepository categoryRepository)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
    }
    async Task<Dictionary<string, Dictionary<string, int>>> IRequestHandler<GetProductFiltersQuery, Dictionary<string, Dictionary<string, int>>>.Handle(GetProductFiltersQuery request, CancellationToken cancellationToken)
    {
        var category = _categoryRepository.GetBySlugAsync(request.categorySlug, cancellationToken).Result;
        if (category == null)
        {
            return [];
        }

        // Отримуємо всі підкатегорії рекурсивно
        var subcategories = await _categoryRepository.GetAllSubcategoriesRecursiveAsync(category.Id, cancellationToken);

        // Створюємо список ID всіх категорій (включаючи поточну та всі підкатегорії)
        var categoryIds = new List<Guid> { category.Id };
        categoryIds.AddRange(subcategories.Select(c => c.Id));


        // Отримання пагінованих даних
        var products = await _repository.GetAllAsync(
            filter: p => categoryIds.Contains(p.CategoryId),
            status: !string.IsNullOrEmpty(request.status) ? request.status : "Approved",
            cancellationToken: cancellationToken,
            includes: p => p.Company
        );

        // Дістаємо список всіх атрибутів продуктів
        var productAttributesList = products.SelectMany(p => p.Attributes!).ToList();

        // Групуємо атрибути за ключем та створюємо словник з підрахунком кількості кожного значення
        var productAttributesDictionary = productAttributesList
            .GroupBy(kvp => kvp.Key)
            .ToDictionary(
                group => group.Key,
                group => group.GroupBy(kvp => kvp.Value)
                             .ToDictionary(valueGroup => valueGroup.Key, valueGroup => valueGroup.Count())
            );

        // Додаємо фільтр за компанією з підрахунком кількості
        var companyGroups = products.GroupBy(p => p.Company.Name)
                                   .ToDictionary(g => g.Key, g => g.Count());
        productAttributesDictionary["Компанії"] = companyGroups;

        return productAttributesDictionary;
    }
}
