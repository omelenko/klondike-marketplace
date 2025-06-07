using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, PaginatedResponse<ProductResponse>>
{
    private readonly IProductRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetProductsByCategoryQueryHandler(
        IProductRepository repository,
        ICategoryRepository categoryRepository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<ProductResponse>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо категорію та всі її підкатегорії
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category == null)
            throw new InvalidOperationException($"Category with ID {request.CategoryId} not found.");

        // Отримуємо всі підкатегорії рекурсивно
        var subcategories = await _categoryRepository.GetAllSubcategoriesRecursiveAsync(request.CategoryId, cancellationToken);

        // Створюємо список ID всіх категорій (включаючи поточну та всі підкатегорії)
        var categoryIds = new List<Guid> { request.CategoryId };
        categoryIds.AddRange(subcategories.Select(c => c.Id));

        // Отримання загальної кількості продуктів у цих категоріях
        var totalCountQuery = await _repository.GetAllAsync(
            filter: p => categoryIds.Contains(p.CategoryId) &&
            (p.Status == Domain.Entities.ProductStatus.Approved || p.IsApproved == true),
            cancellationToken: cancellationToken);
        int total = totalCountQuery.Count();

        // Побудова фільтра
        Expression<Func<Domain.Entities.Product, bool>> filter = p => categoryIds.Contains(p.CategoryId) &&
                           (p.Status == Domain.Entities.ProductStatus.Approved ||
                           p.IsApproved == true);
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = p => categoryIds.Contains(p.CategoryId) &&
                          (p.Name.Contains(request.Filter) ||
                           p.Description.Contains(request.Filter) ||
                           p.Slug.Value.Contains(request.Filter) ||
                           p.Company.Name.Contains(request.Filter)) &&
                           (p.Status == Domain.Entities.ProductStatus.Approved ||
                           p.IsApproved == true);
        }

        // Отримання пагінованих даних
        var products = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize,
            cancellationToken: cancellationToken
        );

        var mappedData = _mapper.Map<List<ProductResponse>>(products);

        // Обчислення метаданих пагінації
        int page = request.Page ?? 1;
        int pageSize = request.PageSize ?? 15;
        int lastPage = (int)Math.Ceiling(total / (double)pageSize);
        int from = ((page - 1) * pageSize) + 1;
        int to = Math.Min(from + pageSize - 1, total);

        // Формування URL-адрес
        var queryParams = new Dictionary<string, string?>
        {
            { "filter", request.Filter },
            { "orderBy", request.OrderBy },
            { "descending", request.Descending.ToString().ToLower() },
            { "pageSize", pageSize.ToString() }
        };

        string BuildUrl(int pageNum) =>
            $"{_baseUrl}/categories/{request.CategoryId}/products?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<ProductResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/categories/{request.CategoryId}/products",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}