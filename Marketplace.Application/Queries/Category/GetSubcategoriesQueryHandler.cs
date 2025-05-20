﻿using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Category;

public class GetSubcategoriesQueryHandler :
    PaginatedQueryHandler<GetSubcategoriesQuery, Domain.Entities.Category, CategoryResponse>,
    IRequestHandler<GetSubcategoriesQuery, PaginatedResponse<CategoryResponse>>
{
    private readonly ICategoryRepository _repository;

    public GetSubcategoriesQueryHandler(
        ICategoryRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CategoryResponse>> Handle(GetSubcategoriesQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо категорію за ID
        var category = await _repository.GetByIdAsync(request.ParentId, cancellationToken);
        if (category == null)
            throw new InvalidOperationException($"Category with ID '{request.ParentId}' not found.");

        // Визначаємо параметри для включення (includes)
        var includes = new List<Expression<Func<Domain.Entities.Category, object>>>();

        // Додаємо включення на основі параметра include
        if (!string.IsNullOrEmpty(request.Include))
        {
            var includeParams = request.Include.Split(',');
            foreach (var param in includeParams)
            {
                switch (param.Trim().ToLower())
                {
                    case "parent":
                        includes.Add(c => c.Parent);
                        break;
                    case "children":
                        includes.Add(c => c.Children);
                        break;
                }
            }
        }

        // Створюємо фільтр для підкатегорій
        Expression<Func<Domain.Entities.Category, bool>> filter = c => c.ParentId == request.ParentId;

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: includes.ToArray());

        // Створюємо пагіновану відповідь
        var response = CreatePaginatedResponse(request, pagedResult, $"categories/{category.Slug.Value}/subcategories");

        return response;
    }
}
