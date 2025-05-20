﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.ProductImage;

public class GetSellerProductImagesQueryHandler :
    PaginatedQueryHandler<GetSellerProductImagesQuery, Domain.Entities.ProductImage, ProductImageResponse>,
    IRequestHandler<GetSellerProductImagesQuery, PaginatedResponse<ProductImageResponse>>
{
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public GetSellerProductImagesQueryHandler(
        IProductImageRepository productImageRepository,
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _productImageRepository = productImageRepository;
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<PaginatedResponse<ProductImageResponse>> Handle(GetSellerProductImagesQuery request, CancellationToken cancellationToken)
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

        // Отримуємо продукт
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null || !companyIds.Contains(product.CompanyId))
            return null;

        // Створюємо фільтр для отримання зображень продукту
        Expression<Func<Domain.Entities.ProductImage, bool>> filter = pi => pi.ProductId == request.ProductId;

        // Отримуємо пагіновані дані
        var pagedResult = await _productImageRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "Order",
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.ProductImage, object>>[] {
                pi => pi.Product
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/sellers/me/products/{request.ProductId}/images");
    }
}
