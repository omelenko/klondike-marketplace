using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Queries.Product;

public class GetProductFiltersQueryHandler : IRequestHandler<GetProductFiltersQuery, Dictionary<string, List<string>>>
{
    private readonly IProductRepository _repository;

    public GetProductFiltersQueryHandler(
        IProductRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
    }
    Task<Dictionary<string, List<string>>> IRequestHandler<GetProductFiltersQuery, Dictionary<string, List<string>>>.Handle(GetProductFiltersQuery request, CancellationToken cancellationToken)
    {
        // Дістаємо список продуктів за категорією
        var products = _repository.GetProductsByCategoryAsync(request.categoryId, cancellationToken, p => p.Company);

        // Дістаємо список всіх атрибутів продуктів
        var productAttributesList = products.Result.SelectMany(p => p.Attributes!).ToList();

        // Групуємо атрибути за ключем та створюємо словник так,
        // щоб на кожен ключ були відповідні значення з кожного продукта але в виді списку
        var productAttributesDictionary = productAttributesList
            .GroupBy(kvp => kvp.Key)
            .ToDictionary(
                group => group.Key,
                group => group.Select(kvp => kvp.Value).ToList()
            );

        // Додаємо фільтр за компанією
        productAttributesDictionary["Компанії"] = products.Result.Select(p => p.Company.Name).Distinct().ToList();

        return Task.FromResult(productAttributesDictionary);
    }
}
