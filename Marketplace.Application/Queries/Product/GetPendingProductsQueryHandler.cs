﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetPendingProductsQueryHandler :
    PaginatedQueryHandler<GetPendingProductsQuery, Domain.Entities.Product, ProductResponse>,
    IRequestHandler<GetPendingProductsQuery, PaginatedResponse<ProductResponse>>
{
    private readonly IProductRepository _repository;

    public GetPendingProductsQueryHandler(
        IProductRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ProductResponse>> Handle(GetPendingProductsQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання продуктів, які очікують на модерацію
        Expression<Func<Domain.Entities.Product, bool>> filter = p => p.Status == ProductStatus.Pending;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(p => 
                p.Name.Contains(request.Filter) ||
                p.Description.Contains(request.Filter) ||
                p.Slug.Value.Contains(request.Filter) ||
                p.Company.Name.Contains(request.Filter) ||
                p.Category.Name.Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt",
            descending: request.OrderBy == null ? true : request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Product, object>>[] {
                p => p.Company,
                p => p.Category
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "api/moderators/products");
    }
}
