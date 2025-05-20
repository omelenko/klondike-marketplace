﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Order;

public class GetSellerOrderQueryHandler : IRequestHandler<GetSellerOrderQuery, OrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetSellerOrderQueryHandler(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        ICompanyUserRepository companyUserRepository,
        IProductRepository productRepository,
        IMapper mapper)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _companyUserRepository = companyUserRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<OrderResponse> Handle(GetSellerOrderQuery request, CancellationToken cancellationToken)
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

        // Отримуємо елементи замовлення, які містять продукти продавця
        var orderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => oi.OrderId == request.OrderId && productIds.Contains(oi.ProductId),
            cancellationToken: cancellationToken
        );

        if (!orderItems.Any())
            return null;

        // Отримуємо замовлення
        var order = await _orderRepository.GetByIdAsync(
            request.OrderId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.Order, object>>[] {
                o => o.Customer,
                o => o.ShippingAddress,
                o => o.ShippingMethod
            });

        if (order == null)
            return null;

        return _mapper.Map<OrderResponse>(order);
    }
}
