﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Payment;

public class GetPaymentsByUserIdQueryHandler :
    PaginatedQueryHandler<GetPaymentsByUserIdQuery, Domain.Entities.Payment, PaymentResponse>,
    IRequestHandler<GetPaymentsByUserIdQuery, PaginatedResponse<PaymentResponse>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;

    public GetPaymentsByUserIdQueryHandler(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
    }

    public async Task<PaginatedResponse<PaymentResponse>> Handle(GetPaymentsByUserIdQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо ID замовлень користувача
        var userOrderIds = await _orderRepository.GetOrderIdsByUserIdAsync(request.UserId, cancellationToken);

        if (userOrderIds == null || !userOrderIds.Any())
        {
            // Якщо у користувача немає замовлень, повертаємо порожній список
            return new PaginatedResponse<PaymentResponse>
            {
                Data = new List<PaymentResponse>(),
                Total = 0,
                CurrentPage = request.Page ?? 1,
                PerPage = request.PageSize ?? 15
            };
        }

        // Створюємо фільтр для отримання платежів за замовленнями користувача
        Expression<Func<Domain.Entities.Payment, bool>> filter = p => userOrderIds.Contains(p.OrderId);

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(p =>
                p.PaymentMethod.ToString().Contains(request.Filter) ||
                p.Status.ToString().Contains(request.Filter) ||
                p.Amount.Amount.ToString().Contains(request.Filter) ||
                p.Amount.Currency.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _paymentRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Payment, object>>[] {
                p => p.Order
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/payments");
    }
}
