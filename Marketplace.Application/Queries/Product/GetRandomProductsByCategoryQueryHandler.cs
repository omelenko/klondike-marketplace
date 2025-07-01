using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetRandomProductsByCategoryQueryHandler : IRequestHandler<GetRandomProductsByCategoryQuery, List<ProductResponse>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public GetRandomProductsByCategoryQueryHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<List<ProductResponse>> Handle(GetRandomProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо категорію та всі її підкатегорії
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category == null)
        {
            return new List<ProductResponse>();
        }

        // Отримуємо всі підкатегорії рекурсивно
        var subcategories = await _categoryRepository.GetAllSubcategoriesRecursiveAsync(request.CategoryId, cancellationToken);
        var categoryIds = new List<Guid> { request.CategoryId };
        categoryIds.AddRange(subcategories.Select(c => c.Id));

        // Створюємо фільтр для продуктів категорії
        Expression<Func<Domain.Entities.Product, bool>> filter = p => categoryIds.Contains(p.CategoryId);

        // Додаємо фільтр статусу якщо вказано
        if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<Domain.Entities.ProductStatus>(request.Status, out var status))
        {
            filter = p => categoryIds.Contains(p.CategoryId) && p.Status == status;
        }

        // Отримуємо всі продукти категорії
        var allProducts = await _productRepository.GetAllAsync(
            filter: filter,
            cancellationToken: cancellationToken,
            includes: [p => p.Images, p => p.Category, p => p.Company]
        );

        // Перемішуємо продукти рандомно
        var random = new Random();
        var shuffledProducts = allProducts.OrderBy(x => random.Next()).ToList();

        // Обмежуємо кількість якщо вказано
        if (request.Count.HasValue && request.Count.Value > 0)
        {
            shuffledProducts = shuffledProducts.Take(request.Count.Value).ToList();
        }

        // Маппінг до DTO
        return _mapper.Map<List<ProductResponse>>(shuffledProducts);
    }
}
