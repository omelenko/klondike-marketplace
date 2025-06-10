using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Category;

public class GetAllCategoryQueryHandler :
    PaginatedQueryHandler<GetAllCategoryQuery, Domain.Entities.Category, CategoryResponse>,
    IRequestHandler<GetAllCategoryQuery, PaginatedResponse<CategoryResponse>>
{
    private readonly ICategoryRepository _repository;
    private readonly IProductRepository _productRepository;

    public GetAllCategoryQueryHandler(
        ICategoryRepository repository,
        IProductRepository productRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
        _productRepository = productRepository;
    }

    public async Task<PaginatedResponse<CategoryResponse>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Category, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Name.Contains(request.Filter) ||
                    a.Slug.Value.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Category, object>>[] {
                c => c.Parent,
                c => c.Children
            }
        );

        // Мапимо категорії та додаємо кількість продуктів
        var categoryResponses = new List<CategoryResponse>();
        foreach (var category in pagedResult.Items)
        {
            var categoryResponse = Mapper.Map<CategoryResponse>(category);
            categoryResponse.ProductCount = await _productRepository.CountByCategoryAsync(category.Id, cancellationToken);
            categoryResponses.Add(categoryResponse);
        }

        // Створюємо пагіновану відповідь з оновленими даними
        var response = CreatePaginatedResponse(request, pagedResult, "categories");
        response.Data = categoryResponses;
        return response;
    }
}
