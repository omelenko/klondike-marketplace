﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Order;

public class GetOrdersByUserIdQueryHandler :
    PaginatedQueryHandler<GetOrdersByUserIdQuery, Domain.Entities.Order, OrderResponse>,
    IRequestHandler<GetOrdersByUserIdQuery, PaginatedResponse<OrderResponse>>
{
    private readonly IOrderRepository _repository;

    public GetOrdersByUserIdQueryHandler(
        IOrderRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<OrderResponse>> Handle(GetOrdersByUserIdQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання замовлень конкретного користувача
        Expression<Func<Domain.Entities.Order, bool>> filter = o => o.CustomerId == request.UserId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(o =>
                o.Status.ToString().Contains(request.Filter) ||
                o.TotalPrice.Amount.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Order, object>>[] {
                o => o.ShippingMethod,
                o => o.ShippingAddress
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/orders");
    }
}
