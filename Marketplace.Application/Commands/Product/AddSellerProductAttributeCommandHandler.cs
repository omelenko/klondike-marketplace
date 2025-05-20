﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class AddSellerProductAttributeCommandHandler : IRequestHandler<AddSellerProductAttributeCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public AddSellerProductAttributeCommandHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(AddSellerProductAttributeCommand request, CancellationToken cancellationToken)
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

        // Ініціалізуємо атрибути, якщо вони ще не існують
        if (product.Attributes == null)
            product.Attributes = new Dictionary<string, string>();

        // Додаємо або оновлюємо атрибут
        product.Attributes[request.Key] = request.Value;

        // Зберігаємо зміни
        await _productRepository.UpdateAsync(product, cancellationToken);
        return true;
    }
}
