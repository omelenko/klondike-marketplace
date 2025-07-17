using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Application.Services;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetAllProductQueryHandler :
    PaginatedQueryHandler<GetAllProductQuery, Domain.Entities.Product, ProductResponse>,
    IRequestHandler<GetAllProductQuery, PaginatedResponse<ProductResponse>>
{
    private readonly IProductRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICategoryHierarchyService _categoryHierarchyService;

    public GetAllProductQueryHandler(
        IProductRepository repository,
        ICategoryRepository categoryRepository,
        IConfiguration configuration,
        IMapper mapper,
        ICategoryHierarchyService categoryHierarchyService) : base(configuration, mapper)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _categoryHierarchyService = categoryHierarchyService;
    }

    public async Task<PaginatedResponse<ProductResponse>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
    {
        // Створюємо комбінований фільтр
        Expression<Func<Domain.Entities.Product, bool>>? filter = null;

        // Якщо вказана категорія, отримуємо всі її підкатегорії
        List<Guid> categoryIds = new List<Guid>();
        if (request.CategoryId.HasValue)
        {
            categoryIds.Add(request.CategoryId.Value);

            // Отримуємо всі підкатегорії рекурсивно
            var subcategories = await _categoryRepository.GetAllSubcategoriesRecursiveAsync(request.CategoryId.Value, cancellationToken);
            categoryIds.AddRange(subcategories.Select(c => c.Id));
        }

        // Створюємо базовий фільтр без складних joins
        filter = p =>
            // Фільтр за статусом
            (!request.Status.HasValue || p.Status == request.Status.Value) &&
            // Фільтр за категорією (включаючи субкатегорії)
            (!request.CategoryId.HasValue || categoryIds.Contains(p.CategoryId)) &&
            // Фільтр за запасами
            (string.IsNullOrEmpty(request.Stock) ||
                (request.Stock == "in-stock" && p.Stock > 10) ||
                (request.Stock == "low-stock" && p.Stock > 0 && p.Stock <= 10) ||
                (request.Stock == "out-of-stock" && p.Stock == 0)) &&
            // Простий текстовий пошук тільки по полях Product (нечутливий до регістру)
            (string.IsNullOrEmpty(request.Filter) ||
                p.Name.ToLower().Contains(request.Filter.ToLower()) ||
                p.Description.ToLower().Contains(request.Filter.ToLower()) ||
                p.Slug.Value.ToLower().Contains(request.Filter.ToLower()));

        // Отримуємо пагіновані дані з ієрархією категорій
        var pagedResult = await _repository.GetPagedWithCategoryHierarchyAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Debug: Check if products have images loaded
        // Console.WriteLine($"Retrieved {pagedResult.Items.Count} products");
        // foreach (var product in pagedResult.Items.Take(3))
        // {
        //     Console.WriteLine($"Product {product.Name} has {product.Images?.Count ?? 0} images");
        // }

        // Створюємо пагіновану відповідь
        var response = CreatePaginatedResponse(request, pagedResult, "products");

        // Оновлюємо CategoryName з ієрархією для кожного продукту
        foreach (var productResponse in response.Data)
        {
            if (productResponse.CategoryId != Guid.Empty)
            {
                productResponse.CategoryName = await _categoryHierarchyService.GetCategoryHierarchyAsync(
                    productResponse.CategoryId,
                    cancellationToken);
            }
        }

        return response;
    }
}
