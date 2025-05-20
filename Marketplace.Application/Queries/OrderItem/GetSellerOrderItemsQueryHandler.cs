﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.OrderItem;

public class GetSellerOrderItemsQueryHandler :
    PaginatedQueryHandler<GetSellerOrderItemsQuery, Domain.Entities.OrderItem, OrderItemResponse>,
    IRequestHandler<GetSellerOrderItemsQuery, PaginatedResponse<OrderItemResponse>>
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IProductRepository _productRepository;

    public GetSellerOrderItemsQueryHandler(
        IOrderItemRepository orderItemRepository,
        ICompanyUserRepository companyUserRepository,
        IProductRepository productRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _orderItemRepository = orderItemRepository;
        _companyUserRepository = companyUserRepository;
        _productRepository = productRepository;
    }

    public async Task<PaginatedResponse<OrderItemResponse>> Handle(GetSellerOrderItemsQuery request, CancellationToken cancellationToken)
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

        // Створюємо фільтр для отримання елементів замовлення, які містять продукти продавця
        Expression<Func<Domain.Entities.OrderItem, bool>> filter = oi => 
            oi.OrderId == request.OrderId && productIds.Contains(oi.ProductId);

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(oi => 
                oi.Product.Name.Contains(request.Filter) ||
                oi.Product.Description.Contains(request.Filter) ||
                oi.Quantity.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _orderItemRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt",
            descending: request.OrderBy == null ? true : request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderItem, object>>[] {
                oi => oi.Product,
                oi => oi.Order
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/sellers/me/orders/{request.OrderId}/items");
    }
}
