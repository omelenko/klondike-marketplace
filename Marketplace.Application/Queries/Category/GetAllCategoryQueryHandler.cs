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

    public GetAllCategoryQueryHandler(
        ICategoryRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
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

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "categories");
    }
}
