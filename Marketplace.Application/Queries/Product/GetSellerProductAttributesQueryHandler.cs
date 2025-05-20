﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public class GetSellerProductAttributesQueryHandler : IRequestHandler<GetSellerProductAttributesQuery, Dictionary<string, string>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public GetSellerProductAttributesQueryHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<Dictionary<string, string>> Handle(GetSellerProductAttributesQuery request, CancellationToken cancellationToken)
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

        // Повертаємо атрибути продукту
        return product.Attributes ?? new Dictionary<string, string>();
    }
}
