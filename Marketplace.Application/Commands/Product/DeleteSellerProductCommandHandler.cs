﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class DeleteSellerProductCommandHandler : IRequestHandler<DeleteSellerProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public DeleteSellerProductCommandHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(DeleteSellerProductCommand request, CancellationToken cancellationToken)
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

        // Видаляємо продукт
        await _productRepository.DeleteAsync(product.Id, cancellationToken);
        return true;
    }
}
