﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class DeleteSellerProductAttributeCommandHandler : IRequestHandler<DeleteSellerProductAttributeCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public DeleteSellerProductAttributeCommandHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(DeleteSellerProductAttributeCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо компанії, до яких належить продавець
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.SellerId,
            cancellationToken: cancellationToken
        );

        if (!companyUsers.Any())
            return false;

        // Отримуємо ID компаній продавця
        var companyIds = companyUsers.Select(cu => cu.CompanyId).ToList();

        // Отримуємо продукт
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null || !companyIds.Contains(product.CompanyId))
            return false;

        // Перевіряємо, чи існують атрибути та ключ
        if (product.Attributes == null || !product.Attributes.ContainsKey(request.Key))
            return false;

        // Видаляємо атрибут
        product.Attributes.Remove(request.Key);

        // Зберігаємо зміни
        await _productRepository.UpdateAsync(product, cancellationToken);
        return true;
    }
}
