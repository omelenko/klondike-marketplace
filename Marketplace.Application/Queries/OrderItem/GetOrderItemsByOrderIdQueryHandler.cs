﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.OrderItem;

public class GetOrderItemsByOrderIdQueryHandler :
    PaginatedQueryHandler<GetOrderItemsByOrderIdQuery, Domain.Entities.OrderItem, OrderItemResponse>,
    IRequestHandler<GetOrderItemsByOrderIdQuery, PaginatedResponse<OrderItemResponse>>
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IOrderRepository _orderRepository;

    public GetOrderItemsByOrderIdQueryHandler(
        IOrderItemRepository orderItemRepository,
        IOrderRepository orderRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _orderItemRepository = orderItemRepository;
        _orderRepository = orderRepository;
    }

    public async Task<PaginatedResponse<OrderItemResponse>> Handle(GetOrderItemsByOrderIdQuery request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи замовлення належить користувачу
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null || order.CustomerId != request.UserId)
            return null;

        // Створюємо фільтр для отримання елементів конкретного замовлення
        Expression<Func<Domain.Entities.OrderItem, bool>> filter = oi => oi.OrderId == request.OrderId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(oi =>
                oi.Product.Name.Contains(request.Filter) ||
                oi.Product.Description.Contains(request.Filter) ||
                oi.Price.Amount.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _orderItemRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderItem, object>>[] {
                oi => oi.Product,
                oi => oi.Product.Company
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/orders/{request.OrderId}/items");
    }
}
