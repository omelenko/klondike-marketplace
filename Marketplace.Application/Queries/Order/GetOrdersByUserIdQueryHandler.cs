﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Marketplace.Infrastructure.Persistence;

namespace Marketplace.Application.Queries.Order;

public class GetOrdersByUserIdQueryHandler :
    PaginatedQueryHandler<GetOrdersByUserIdQuery, Domain.Entities.Order, OrderResponse>,
    IRequestHandler<GetOrdersByUserIdQuery, PaginatedResponse<OrderResponse>>
{
    private readonly IOrderRepository _repository;
    private readonly MarketplaceDbContext _context;

    public GetOrdersByUserIdQueryHandler(
        IOrderRepository repository,
        IConfiguration configuration,
        IMapper mapper,
        MarketplaceDbContext context) : base(configuration, mapper)
    {
        _repository = repository;
        _context = context;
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
                o => o.ShippingAddress,
                o => o.Customer
            }
        );

        // Отримуємо Payment інформацію для кожного замовлення
        var orderIds = pagedResult.Items.Select(o => o.Id).ToList();
        var payments = await _context.Set<Domain.Entities.Payment>()
            .Where(p => orderIds.Contains(p.OrderId))
            .ToListAsync(cancellationToken);

        // Отримуємо кількість товарів для кожного замовлення
        var orderItems = await _context.Set<Domain.Entities.OrderItem>()
            .Where(oi => orderIds.Contains(oi.OrderId))
            .GroupBy(oi => oi.OrderId)
            .Select(g => new { OrderId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        // Мапимо результати та додаємо Payment інформацію
        var orderResponses = new List<OrderResponse>();
        foreach (var order in pagedResult.Items)
        {
            var orderResponse = Mapper.Map<OrderResponse>(order);

            // Додаємо Payment інформацію
            var payment = payments.FirstOrDefault(p => p.OrderId == order.Id);
            if (payment != null)
            {
                orderResponse.PaymentStatus = payment.Status;
                orderResponse.PaymentMethod = payment.PaymentMethod;
                orderResponse.PaymentStatusText = payment.Status.ToString();
                orderResponse.PaymentMethodText = payment.PaymentMethod.ToString();
            }
            else
            {
                // Встановлюємо значення за замовчуванням для замовлень без платежів
                orderResponse.PaymentStatus = null;
                orderResponse.PaymentMethod = null;
                orderResponse.PaymentStatusText = "Unknown";
                orderResponse.PaymentMethodText = "Unknown";
            }

            // Додаємо кількість товарів
            var itemCount = orderItems.FirstOrDefault(oi => oi.OrderId == order.Id);
            orderResponse.ItemsCount = itemCount?.Count ?? 0;

            orderResponses.Add(orderResponse);
        }

        // Створюємо пагіновану відповідь з оновленими даними
        var response = CreatePaginatedResponse(request, pagedResult, $"api/users/me/orders");
        response.Data = orderResponses;
        return response;
    }
}
