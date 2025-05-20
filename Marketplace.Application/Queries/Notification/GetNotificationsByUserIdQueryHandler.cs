﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Notification;

public class GetNotificationsByUserIdQueryHandler :
    PaginatedQueryHandler<GetNotificationsByUserIdQuery, Domain.Entities.Notification, NotificationResponse>,
    IRequestHandler<GetNotificationsByUserIdQuery, PaginatedResponse<NotificationResponse>>
{
    private readonly INotificationRepository _repository;

    public GetNotificationsByUserIdQueryHandler(
        INotificationRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<NotificationResponse>> Handle(GetNotificationsByUserIdQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання сповіщень конкретного користувача
        Expression<Func<Domain.Entities.Notification, bool>> filter = n => n.UserId == request.UserId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(n => 
                n.Title.Contains(request.Filter) ||
                n.Text.Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/notifications");
    }
}
