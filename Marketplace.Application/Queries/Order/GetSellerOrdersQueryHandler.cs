﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Order;

public class GetSellerOrdersQueryHandler :
    PaginatedQueryHandler<GetSellerOrdersQuery, Domain.Entities.Order, OrderResponse>,
    IRequestHandler<GetSellerOrdersQuery, PaginatedResponse<OrderResponse>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IProductRepository _productRepository;

    public GetSellerOrdersQueryHandler(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        ICompanyUserRepository companyUserRepository,
        IProductRepository productRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _companyUserRepository = companyUserRepository;
        _productRepository = productRepository;
    }

    public async Task<PaginatedResponse<OrderResponse>> Handle(GetSellerOrdersQuery request, CancellationToken cancellationToken)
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

        // Отримуємо продукти компаній продавця
        var products = await _productRepository.GetAllAsync(
            filter: p => companyIds.Contains(p.CompanyId),
            cancellationToken: cancellationToken
        );

        if (!products.Any())
            return null;

        // Отримуємо ID продуктів компаній продавця
        var productIds = products.Select(p => p.Id).ToList();

        // Отримуємо елементи замовлень, які містять продукти продавця
        var orderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => productIds.Contains(oi.ProductId),
            cancellationToken: cancellationToken
        );

        if (!orderItems.Any())
            return null;

        // Отримуємо ID замовлень, які містять продукти продавця
        var orderIds = orderItems.Select(oi => oi.OrderId).Distinct().ToList();

        // Створюємо фільтр для отримання замовлень, які містять продукти продавця
        Expression<Func<Domain.Entities.Order, bool>> filter = o => orderIds.Contains(o.Id);

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(o => 
                o.Customer.Username.Contains(request.Filter) ||
                o.Customer.Email.Value.Contains(request.Filter) ||
                o.Status.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _orderRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt",
            descending: request.OrderBy == null ? true : request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Order, object>>[] {
                o => o.Customer,
                o => o.ShippingAddress,
                o => o.ShippingMethod
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "api/sellers/me/orders");
    }
}
