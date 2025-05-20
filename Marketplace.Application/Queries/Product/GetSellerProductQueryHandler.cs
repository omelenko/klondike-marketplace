﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetSellerProductQueryHandler : IRequestHandler<GetSellerProductQuery, ProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IMapper _mapper;

    public GetSellerProductQueryHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
        _mapper = mapper;
    }

    public async Task<ProductResponse> Handle(GetSellerProductQuery request, CancellationToken cancellationToken)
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
        var product = await _productRepository.GetByIdAsync(
            request.ProductId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.Product, object>>[] {
                p => p.Company,
                p => p.Category
            });

        // Перевіряємо, чи продукт належить компанії продавця
        if (product == null || !companyIds.Contains(product.CompanyId))
            return null;

        return _mapper.Map<ProductResponse>(product);
    }
}
