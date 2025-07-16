﻿using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Category;

public class GetRootCategoriesQueryHandler :
    PaginatedQueryHandler<GetRootCategoriesQuery, Domain.Entities.Category, CategoryResponse>,
    IRequestHandler<GetRootCategoriesQuery, PaginatedResponse<CategoryResponse>>
{
    private readonly ICategoryRepository _repository;

    public GetRootCategoriesQueryHandler(
        ICategoryRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CategoryResponse>> Handle(GetRootCategoriesQuery request, CancellationToken cancellationToken)
    {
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

        // Створюємо фільтр для кореневих категорій
        Expression<Func<Domain.Entities.Category, bool>> filter = c => c.ParentId == null;

        // Додаємо фільтрацію за назвою, якщо вказано (нечутливий до регістру)
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filter = c => c.ParentId == null && c.Name.ToLower().Contains(filterLower);
        }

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
        return CreatePaginatedResponse(request, pagedResult, "categories");
    }
}
