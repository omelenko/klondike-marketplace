using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Queries.Category;

public class GetCategoryStatsQueryHandler : IRequestHandler<GetCategoryStatsQuery, CategoryStatsResponse>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;

    public GetCategoryStatsQueryHandler(
        ICategoryRepository categoryRepository,
        IProductRepository productRepository)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
    }

    public async Task<CategoryStatsResponse> Handle(GetCategoryStatsQuery request, CancellationToken cancellationToken)
    {
        Console.WriteLine("📊 Calculating category statistics...");

        // Отримуємо всі категорії
        var allCategories = await _categoryRepository.GetAllAsync(cancellationToken: cancellationToken);
        var totalCategories = allCategories.Count();

        // Кількість кореневих категорій (без батьківської категорії)
        var rootCategories = allCategories.Count(c => c.ParentId == Guid.Empty || c.ParentId == null);

        // Загальна кількість продуктів
        var totalProducts = await _productRepository.CountAsync(null, cancellationToken);

        // Кількість категорій з продуктами та порожніх категорій
        var categoriesWithProducts = 0;
        var emptyCategories = 0;
        var totalProductsInCategories = 0;

        foreach (var category in allCategories)
        {
            var productCount = await _productRepository.CountByCategoryAsync(category.Id, cancellationToken);
            if (productCount > 0)
            {
                categoriesWithProducts++;
                totalProductsInCategories += productCount;
            }
            else
            {
                emptyCategories++;
            }
        }

        // Максимальна глибина ієрархії
        var maxDepth = CalculateMaxDepth(allCategories);

        // Середня кількість продуктів на категорію
        var averageProductsPerCategory = totalCategories > 0 
            ? Math.Round((double)totalProductsInCategories / totalCategories, 2) 
            : 0;

        var stats = new CategoryStatsResponse(
            totalCategories,
            rootCategories,
            totalProducts,
            categoriesWithProducts,
            emptyCategories,
            maxDepth,
            averageProductsPerCategory
        );

        Console.WriteLine($"📊 Category stats calculated: {totalCategories} total, {rootCategories} root, {totalProducts} products");

        return stats;
    }

    private int CalculateMaxDepth(IEnumerable<Domain.Entities.Category> categories)
    {
        var categoryDict = categories.ToDictionary(c => c.Id, c => c);
        var maxDepth = 0;

        foreach (var category in categories.Where(c => c.ParentId == Guid.Empty || c.ParentId == null))
        {
            var depth = CalculateDepth(category, categoryDict, 1);
            maxDepth = Math.Max(maxDepth, depth);
        }

        return maxDepth;
    }

    private int CalculateDepth(Domain.Entities.Category category, Dictionary<Guid, Domain.Entities.Category> categoryDict, int currentDepth)
    {
        var children = categoryDict.Values.Where(c => c.ParentId == category.Id);
        if (!children.Any())
        {
            return currentDepth;
        }

        var maxChildDepth = currentDepth;
        foreach (var child in children)
        {
            var childDepth = CalculateDepth(child, categoryDict, currentDepth + 1);
            maxChildDepth = Math.Max(maxChildDepth, childDepth);
        }

        return maxChildDepth;
    }
}
