﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Analytics;

public class GetSellerCompanyAnalyticsQueryHandler : IRequestHandler<GetSellerCompanyAnalyticsQuery, CompanyAnalyticsResponse>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IMapper _mapper;

    public GetSellerCompanyAnalyticsQueryHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository,
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IOrderItemRepository orderItemRepository,
        IMapper mapper)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _orderItemRepository = orderItemRepository;
        _mapper = mapper;
    }

    public async Task<CompanyAnalyticsResponse> Handle(GetSellerCompanyAnalyticsQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо компанії, до яких належить продавець
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.SellerId && cu.IsOwner,
            cancellationToken: cancellationToken
        );

        if (!companyUsers.Any())
            return null;

        // Отримуємо компанію продавця (беремо першу, якщо їх кілька)
        var companyUser = companyUsers.First();
        var company = await _companyRepository.GetByIdAsync(
            companyUser.CompanyId,
            cancellationToken,
            new Expression<Func<Domain.Entities.Company, object>>[] {
                c => c.ApprovedByUser
            });

        if (company == null)
            return null;

        // Отримуємо продукти компанії
        var products = await _productRepository.GetAllAsync(
            filter: p => p.CompanyId == company.Id,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Product, object>>[] {
                p => p.Category
            }
        );

        // Отримуємо ID продуктів компанії
        var productIds = products.Select(p => p.Id).ToList();

        // Отримуємо елементи замовлень, які містять продукти компанії
        var orderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => productIds.Contains(oi.ProductId),
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderItem, object>>[] {
                oi => oi.Order,
                oi => oi.Order.Customer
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

        // Отримуємо унікальні замовлення
        var orders = orderItems
            .Select(oi => oi.Order)
            .DistinctBy(o => o.Id)
            .ToList();

        // Отримуємо унікальних клієнтів
        var customers = orders
            .Select(o => o.Customer)
            .DistinctBy(c => c.Id)
            .ToList();

        // Створюємо аналітику компанії
        var response = new CompanyAnalyticsResponse
        {
            CompanyId = company.Id,
            CompanyName = company.Name,
            CompanySlug = company.Slug.Value,
            CompanyImage = company.Image?.Value,
            IsApproved = company.ApprovedAt.HasValue,
            IsFeatured = company.IsFeatured,
            TotalProducts = products.Count(),
            TotalOrders = orders.Count(),
            TotalCustomers = customers.Count(),
            TotalRevenue = CalculateTotalRevenue(orderItems),
            TotalProfit = CalculateTotalProfit(orderItems, products),
            AverageOrderValue = CalculateAverageOrderValue(orderItems),
            ConversionRate = CalculateConversionRate(orders, customers),
            RevenueByMonth = GetRevenueByMonth(orderItems),
            ProfitByMonth = GetProfitByMonth(orderItems, products),
            OrdersByMonth = GetOrdersByMonth(orders),
            CustomersByMonth = GetCustomersByMonth(orders),
            ProductsByCategory = GetProductsByCategory(products),
            RevenueByCategory = GetRevenueByCategory(orderItems, products)
        };

        return response;
    }

    private Money CalculateTotalRevenue(IEnumerable<Domain.Entities.OrderItem> orderItems)
    {
        if (!orderItems.Any())
            return new Money(0, Currency.HRN);

        // Групуємо елементи замовлень за валютою
        var revenueByOrderAndCurrency = orderItems
            .GroupBy(oi => new { oi.Order.Id, oi.Price.Currency })
            .Select(g => new
            {
                Currency = g.Key.Currency,
                Revenue = g.Sum(oi => oi.Price.Amount * oi.Quantity)
            })
            .GroupBy(x => x.Currency)
            .Select(g => new
            {
                Currency = g.Key,
                Revenue = g.Sum(x => x.Revenue)
            })
            .OrderByDescending(x => x.Revenue)
            .FirstOrDefault();

        if (revenueByOrderAndCurrency == null)
            return new Money(0, Currency.HRN);

        return new Money(revenueByOrderAndCurrency.Revenue, revenueByOrderAndCurrency.Currency);
    }

    private Money CalculateTotalProfit(IEnumerable<Domain.Entities.OrderItem> orderItems, IEnumerable<Domain.Entities.Product> products)
    {
        if (!orderItems.Any())
            return new Money(0, Currency.HRN);

        // Припускаємо, що прибуток становить 20% від виручки
        var totalRevenue = CalculateTotalRevenue(orderItems);
        return new Money(totalRevenue.Amount * 0.2m, totalRevenue.Currency);
    }

    private Money CalculateAverageOrderValue(IEnumerable<Domain.Entities.OrderItem> orderItems)
    {
        if (!orderItems.Any())
            return new Money(0, Currency.HRN);

        // Групуємо елементи замовлень за замовленням та валютою
        var revenueByOrderAndCurrency = orderItems
            .GroupBy(oi => new { oi.Order.Id, oi.Price.Currency })
            .Select(g => new
            {
                Currency = g.Key.Currency,
                Revenue = g.Sum(oi => oi.Price.Amount * oi.Quantity)
            })
            .GroupBy(x => x.Currency)
            .Select(g => new
            {
                Currency = g.Key,
                Revenue = g.Average(x => x.Revenue)
            })
            .OrderByDescending(x => x.Revenue)
            .FirstOrDefault();

        if (revenueByOrderAndCurrency == null)
            return new Money(0, Currency.HRN);

        return new Money(revenueByOrderAndCurrency.Revenue, revenueByOrderAndCurrency.Currency);
    }

    private double CalculateConversionRate(IEnumerable<Domain.Entities.Order> orders, IEnumerable<Domain.Entities.User> customers)
    {
        if (customers.Count() == 0)
            return 0;

        // Припускаємо, що конверсія - це відношення кількості замовлень до кількості клієнтів
        return (double)orders.Count() / customers.Count();
    }

    private Dictionary<string, Money> GetRevenueByMonth(IEnumerable<Domain.Entities.OrderItem> orderItems)
    {
        // Групуємо елементи замовлень за місяцем та валютою
        var revenueByMonthAndCurrency = orderItems
            .GroupBy(oi => new { oi.CreatedAt.Year, oi.CreatedAt.Month, oi.Price.Currency })
            .Select(g => new
            {
                Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                Currency = g.Key.Currency,
                Revenue = g.Sum(oi => oi.Price.Amount * oi.Quantity)
            })
            .ToList();

        // Вибираємо найпоширенішу валюту
        var mostCommonCurrency = orderItems
            .GroupBy(oi => oi.Price.Currency)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault();

        if (mostCommonCurrency == default)
            mostCommonCurrency = Currency.HRN;

        // Отримуємо всі місяці в діапазоні
        var allMonths = orderItems
            .GroupBy(oi => new { oi.CreatedAt.Year, oi.CreatedAt.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => $"{g.Key.Year}-{g.Key.Month:D2}")
            .ToList();

        // Створюємо словник з виручкою за місяцями
        var result = new Dictionary<string, Money>();
        foreach (var month in allMonths)
        {
            var revenue = revenueByMonthAndCurrency
                .Where(x => x.Month == month && x.Currency == mostCommonCurrency)
                .Sum(x => x.Revenue);
            result[month] = new Money(revenue, mostCommonCurrency);
        }

        return result;
    }

    private Dictionary<string, Money> GetProfitByMonth(IEnumerable<Domain.Entities.OrderItem> orderItems, IEnumerable<Domain.Entities.Product> products)
    {
        // Отримуємо виручку за місяцями
        var revenueByMonth = GetRevenueByMonth(orderItems);

        // Припускаємо, що прибуток становить 20% від виручки
        var result = new Dictionary<string, Money>();
        foreach (var month in revenueByMonth.Keys)
        {
            var revenue = revenueByMonth[month];
            result[month] = new Money(revenue.Amount * 0.2m, revenue.Currency);
        }

        return result;
    }

    private Dictionary<string, int> GetOrdersByMonth(IEnumerable<Domain.Entities.Order> orders)
    {
        return orders
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .ToDictionary(
                g => $"{g.Key.Year}-{g.Key.Month:D2}",
                g => g.Count()
            );
    }

    private Dictionary<string, int> GetCustomersByMonth(IEnumerable<Domain.Entities.Order> orders)
    {
        return orders
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .ToDictionary(
                g => $"{g.Key.Year}-{g.Key.Month:D2}",
                g => g.Select(o => o.CustomerId).Distinct().Count()
            );
    }

    private Dictionary<string, int> GetProductsByCategory(IEnumerable<Domain.Entities.Product> products)
    {
        return products
            .GroupBy(p => p.Category?.Name ?? "Без категорії")
            .ToDictionary(g => g.Key, g => g.Count());
    }

    private Dictionary<string, Money> GetRevenueByCategory(IEnumerable<Domain.Entities.OrderItem> orderItems, IEnumerable<Domain.Entities.Product> products)
    {
        // Створюємо словник продукт -> категорія
        var productCategories = products
            .ToDictionary(p => p.Id, p => p.Category?.Name ?? "Без категорії");

        // Вибираємо найпоширенішу валюту
        var mostCommonCurrency = orderItems
            .GroupBy(oi => oi.Price.Currency)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault();

        if (mostCommonCurrency == default)
            mostCommonCurrency = Currency.HRN;

        // Групуємо елементи замовлень за категорією та валютою
        var revenueByCategoryAndCurrency = orderItems
            .Where(oi => productCategories.ContainsKey(oi.ProductId))
            .GroupBy(oi => new { Category = productCategories[oi.ProductId], oi.Price.Currency })
            .Select(g => new
            {
                Category = g.Key.Category,
                Currency = g.Key.Currency,
                Revenue = g.Sum(oi => oi.Price.Amount * oi.Quantity)
            })
            .ToList();

        // Отримуємо всі категорії
        var allCategories = productCategories.Values.Distinct().ToList();

        // Створюємо словник з виручкою за категоріями
        var result = new Dictionary<string, Money>();
        foreach (var category in allCategories)
        {
            var revenue = revenueByCategoryAndCurrency
                .Where(x => x.Category == category && x.Currency == mostCommonCurrency)
                .Sum(x => x.Revenue);
            result[category] = new Money(revenue, mostCommonCurrency);
        }

        return result;
    }
}
