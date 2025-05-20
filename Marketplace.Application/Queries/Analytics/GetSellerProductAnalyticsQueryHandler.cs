﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Analytics;

public class GetSellerProductAnalyticsQueryHandler : IRequestHandler<GetSellerProductAnalyticsQuery, ProductAnalyticsResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IRatingRepository _ratingRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IMapper _mapper;

    public GetSellerProductAnalyticsQueryHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IOrderItemRepository orderItemRepository,
        IRatingRepository ratingRepository,
        ICompanyUserRepository companyUserRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _orderItemRepository = orderItemRepository;
        _ratingRepository = ratingRepository;
        _companyUserRepository = companyUserRepository;
        _mapper = mapper;
    }

    public async Task<ProductAnalyticsResponse> Handle(GetSellerProductAnalyticsQuery request, CancellationToken cancellationToken)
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

        // Отримуємо всі продукти компаній продавця
        var products = await _productRepository.GetAllAsync(
            filter: p => companyIds.Contains(p.CompanyId),
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Product, object>>[] {
                p => p.Category
            }
        );

        if (!products.Any())
            return new ProductAnalyticsResponse
            {
                TotalProducts = 0,
                ActiveProducts = 0,
                OutOfStockProducts = 0,
                LowStockProducts = 0,
                FeaturedProducts = 0,
                ApprovedProducts = 0,
                PendingApprovalProducts = 0,
                ProductsByCategory = new Dictionary<string, int>(),
                TopSellingProducts = new List<TopProductResponse>(),
                TopViewedProducts = new List<TopProductResponse>(),
                TopRatedProducts = new List<TopProductResponse>()
            };

        // Отримуємо ID продуктів компаній продавця
        var productIds = products.Select(p => p.Id).ToList();

        // Отримуємо всі елементи замовлень, які містять продукти продавця
        var orderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => productIds.Contains(oi.ProductId),
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderItem, object>>[] {
                oi => oi.Order
            }
        );

        // Фільтруємо за датою, якщо вказано
        if (request.StartDate.HasValue)
        {
            orderItems = orderItems.Where(oi => oi.CreatedAt >= request.StartDate.Value).ToList();
        }

        if (request.EndDate.HasValue)
        {
            orderItems = orderItems.Where(oi => oi.CreatedAt <= request.EndDate.Value).ToList();
        }

        // Отримуємо всі рейтинги для продуктів продавця
        var ratings = await _ratingRepository.GetAllAsync(
            filter: r => productIds.Contains(r.ProductId),
            cancellationToken: cancellationToken
        );

        // Створюємо аналітику продуктів
        var response = new ProductAnalyticsResponse
        {
            TotalProducts = products.Count(),
            ActiveProducts = products.Count(p => p.Stock > 0),
            OutOfStockProducts = products.Count(p => p.Stock == 0),
            LowStockProducts = products.Count(p => p.Stock > 0 && p.Stock <= 10),
            FeaturedProducts = 0, // Властивість IsFeatured відсутня в класі Product
            ApprovedProducts = products.Count(p => p.IsApproved),
            PendingApprovalProducts = products.Count(p => !p.IsApproved),
            ProductsByCategory = products
                .GroupBy(p => p.Category.Name)
                .ToDictionary(g => g.Key, g => g.Count()),
            TopSellingProducts = GetTopSellingProducts(products, orderItems, ratings),
            TopViewedProducts = GetTopViewedProducts(products, ratings),
            TopRatedProducts = GetTopRatedProducts(products, ratings)
        };

        return response;
    }

    private List<TopProductResponse> GetTopSellingProducts(IEnumerable<Domain.Entities.Product> products, IEnumerable<Domain.Entities.OrderItem> orderItems, IEnumerable<Domain.Entities.Rating> ratings, int count = 10)
    {
        // Групуємо елементи замовлень за продуктами та підраховуємо кількість проданих одиниць
        var productSales = orderItems
            .GroupBy(oi => oi.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(oi => (int)oi.Quantity));

        // Отримуємо середній рейтинг для кожного продукту
        var productRatings = ratings
            .GroupBy(r => r.ProductId)
            .ToDictionary(g => g.Key, g => g.Average(r => (r.Service + r.DeliveryTime + r.Accuracy) / 3.0));

        // Створюємо список топових продуктів за продажами
        return products
            .OrderByDescending(p => productSales.ContainsKey(p.Id) ? productSales[p.Id] : 0)
            .Take(count)
            .Select(p => new TopProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug.Value,
                Image = p.Meta?.Image?.Value,
                Price = p.Price,
                Quantity = (int)p.Stock,
                Rating = productRatings.ContainsKey(p.Id) ? productRatings[p.Id] : 0,
                Views = 0, // Поки що немає даних про перегляди
                Sales = productSales.ContainsKey(p.Id) ? productSales[p.Id] : 0,
                CategoryName = p.Category?.Name
            })
            .ToList();
    }

    private List<TopProductResponse> GetTopViewedProducts(IEnumerable<Domain.Entities.Product> products, IEnumerable<Domain.Entities.Rating> ratings, int count = 10)
    {
        // Поки що немає даних про перегляди, тому повертаємо просто топові продукти за рейтингом
        return GetTopRatedProducts(products, ratings, count);
    }

    private List<TopProductResponse> GetTopRatedProducts(IEnumerable<Domain.Entities.Product> products, IEnumerable<Domain.Entities.Rating> ratings, int count = 10)
    {
        // Отримуємо середній рейтинг для кожного продукту
        var productRatings = ratings
            .GroupBy(r => r.ProductId)
            .ToDictionary(g => g.Key, g => g.Average(r => (r.Service + r.DeliveryTime + r.Accuracy) / 3.0));

        // Створюємо список топових продуктів за рейтингом
        return products
            .OrderByDescending(p => productRatings.ContainsKey(p.Id) ? productRatings[p.Id] : 0)
            .Take(count)
            .Select(p => new TopProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug.Value,
                Image = p.Meta?.Image?.Value,
                Price = p.Price,
                Quantity = (int)p.Stock,
                Rating = productRatings.ContainsKey(p.Id) ? productRatings[p.Id] : 0,
                Views = 0, // Поки що немає даних про перегляди
                Sales = 0, // Поки що немає даних про продажі
                CategoryName = p.Category?.Name
            })
            .ToList();
    }
}
