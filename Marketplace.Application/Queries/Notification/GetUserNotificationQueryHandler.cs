﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Notification;

public class GetUserNotificationQueryHandler : IRequestHandler<GetUserNotificationQuery, NotificationResponse>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public GetUserNotificationQueryHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationResponse> Handle(GetUserNotificationQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо сповіщення за ID
        var notification = await _repository.GetByIdAsync(request.NotificationId, cancellationToken);
        
        // Перевіряємо, чи сповіщення існує і належить вказаному користувачу
        if (notification == null || notification.UserId != request.UserId)
            return null;

        return _mapper.Map<NotificationResponse>(notification);
    }
}
