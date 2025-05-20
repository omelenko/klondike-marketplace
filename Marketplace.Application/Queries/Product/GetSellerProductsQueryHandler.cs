﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetSellerProductsQueryHandler :
    PaginatedQueryHandler<GetSellerProductsQuery, Domain.Entities.Product, ProductResponse>,
    IRequestHandler<GetSellerProductsQuery, PaginatedResponse<ProductResponse>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public GetSellerProductsQueryHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<PaginatedResponse<ProductResponse>> Handle(GetSellerProductsQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо компанії, до яких належить продавець
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.SellerId,
            cancellationToken: cancellationToken
        );

        if (!companyUsers.Any())
            return null;

        // Отримуємо ID компаній продавця
        var companyIds = companyUsers.Select(cu => cu.CompanyId).ToList();

        // Створюємо фільтр для отримання продуктів компаній продавця
        Expression<Func<Domain.Entities.Product, bool>> filter = p => companyIds.Contains(p.CompanyId);

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(p => 
                p.Name.Contains(request.Filter) ||
                p.Description.Contains(request.Filter) ||
                p.Slug.Value.Contains(request.Filter) ||
                p.Category.Name.Contains(request.Filter) ||
                p.Category.Slug.Value.Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _productRepository.GetPagedAsync(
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
        return CreatePaginatedResponse(request, pagedResult, "api/sellers/me/products");
    }
}
