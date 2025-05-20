﻿using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class PatchSellerProductCommandHandler : IRequestHandler<PatchSellerProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly ICategoryRepository _categoryRepository;

    public PatchSellerProductCommandHandler(
        IProductRepository productRepository,
        ICompanyUserRepository companyUserRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _companyUserRepository = companyUserRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<bool> Handle(PatchSellerProductCommand request, CancellationToken cancellationToken)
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

        // Оновлюємо продукт відповідно до патчу
        foreach (var field in request.PatchData)
        {
            switch (field.Key.ToLower())
            {
                case "name":
                    if (field.Value is string name)
                        product.Name = name;
                    break;
                case "slug":
                    if (field.Value is string slug)
                        product.Slug = new Slug(slug);
                    break;
                case "description":
                    if (field.Value is string description)
                        product.Description = description;
                    break;
                case "price":
                    if (field.Value is decimal price)
                        product.Price = new Money(price, product.Price.Currency);
                    break;
                case "pricecurrency":
                    if (field.Value is string currency && Enum.TryParse<Currency>(currency, out var currencyEnum))
                        product.Price = new Money(product.Price.Amount, currencyEnum);
                    break;
                case "stock":
                    if (field.Value is uint stock)
                        product.Stock = stock;
                    break;
                case "categoryid":
                    if (field.Value is Guid categoryId)
                    {
                        // Перевіряємо, чи існує категорія
                        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
                        if (category == null)
                            throw new InvalidOperationException($"Категорія з ID {categoryId} не знайдена.");
                        
                        product.CategoryId = categoryId;
                    }
                    break;
                case "attributes":
                    if (field.Value is Dictionary<string, string> attributes)
                        product.Attributes = attributes;
                    break;
                case "metatitle":
                    if (field.Value is string metaTitle)
                        product.Meta = product.Meta with { Title = metaTitle };
                    break;
                case "metadescription":
                    if (field.Value is string metaDescription)
                        product.Meta = product.Meta with { Description = metaDescription };
                    break;
                case "metaimage":
                    if (field.Value is string metaImage)
                        product.Meta = product.Meta with { Image = new Url(metaImage) };
                    break;
            }
        }

        await _productRepository.UpdateAsync(product, cancellationToken);
        return true;
    }
}
