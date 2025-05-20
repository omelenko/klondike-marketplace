using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Notification;

public class GetAllNotificationQueryHandler :
    PaginatedQueryHandler<GetAllNotificationQuery, Domain.Entities.Notification, NotificationResponse>,
    IRequestHandler<GetAllNotificationQuery, PaginatedResponse<NotificationResponse>>
{
    private readonly INotificationRepository _repository;

    public GetAllNotificationQueryHandler(
        INotificationRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<NotificationResponse>> Handle(GetAllNotificationQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Notification, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Title.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: n => n.User
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "notifications");
    }
}
