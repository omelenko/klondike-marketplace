﻿using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class UpdateSellerProductCommandHandler : IRequestHandler<UpdateSellerProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateSellerProductCommandHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<bool> Handle(UpdateSellerProductCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"UpdateSellerProductCommand: ProductId={request.ProductId}, SellerId={request.SellerId}");

        // Отримуємо компанії, до яких належить продавець
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.SellerId,
            cancellationToken: cancellationToken
        );

        Console.WriteLine($"Found {companyUsers.Count()} company associations for user {request.SellerId}");

        if (!companyUsers.Any())
        {
            Console.WriteLine("User has no company associations - returning false");
            return false;
        }

        // Отримуємо ID компаній продавця
        var companyIds = companyUsers.Select(cu => cu.CompanyId).ToList();
        Console.WriteLine($"User company IDs: {string.Join(", ", companyIds)}");

        // Отримуємо продукт
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            Console.WriteLine($"Product {request.ProductId} not found");
            return false;
        }

        Console.WriteLine($"Product CompanyId: {product.CompanyId}");

        if (!companyIds.Contains(product.CompanyId))
        {
            Console.WriteLine($"Product company {product.CompanyId} not in user companies {string.Join(", ", companyIds)}");
            return false;
        }

        // Перевіряємо, чи існує категорія, якщо вона вказана
        if (request.CategoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId.Value, cancellationToken);
            if (category == null)
                throw new InvalidOperationException($"Категорія з ID {request.CategoryId.Value} не знайдена.");
        }

        // Оновлюємо продукт
        product.Update(
            name: request.Name,
            slug: request.Slug != null ? new Slug(request.Slug) : null,
            description: request.Description,
            priceCurrency: request.PriceCurrency != null ? (Currency)Enum.Parse(typeof(Currency), request.PriceCurrency) : null,
            priceAmount: request.PriceAmount,
            stock: request.Stock,
            sales: request.Sales,
            categoryId: request.CategoryId,
            attributes: request.Attributes,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            metaImage: request.MetaImage != null ? new Url(request.MetaImage) : null
        );

        await _productRepository.UpdateAsync(product, cancellationToken);
        return true;
    }
}
