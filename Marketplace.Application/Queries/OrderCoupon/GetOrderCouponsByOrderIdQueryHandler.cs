﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.OrderCoupon;

public class GetOrderCouponsByOrderIdQueryHandler :
    PaginatedQueryHandler<GetOrderCouponsByOrderIdQuery, Domain.Entities.OrderCoupon, OrderCouponResponse>,
    IRequestHandler<GetOrderCouponsByOrderIdQuery, PaginatedResponse<OrderCouponResponse>>
{
    private readonly IOrderCouponRepository _orderCouponRepository;
    private readonly IOrderRepository _orderRepository;

    public GetOrderCouponsByOrderIdQueryHandler(
        IOrderCouponRepository orderCouponRepository,
        IOrderRepository orderRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _orderCouponRepository = orderCouponRepository;
        _orderRepository = orderRepository;
    }

    public async Task<PaginatedResponse<OrderCouponResponse>> Handle(GetOrderCouponsByOrderIdQuery request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи замовлення належить користувачу
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null || order.CustomerId != request.UserId)
            return null;

        // Створюємо фільтр для отримання купонів конкретного замовлення
        Expression<Func<Domain.Entities.OrderCoupon, bool>> filter = oc => oc.OrderId == request.OrderId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(oc =>
                oc.Coupon.Code.Contains(request.Filter) ||
                oc.Coupon.Discount.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _orderCouponRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderCoupon, object>>[] {
                oc => oc.Coupon
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/orders/{request.OrderId}/coupons");
    }
}
