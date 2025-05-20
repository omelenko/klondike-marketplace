﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Notification;

public class MarkAllNotificationsAsReadCommandHandler : IRequestHandler<MarkAllNotificationsAsReadCommand, int>
{
    private readonly INotificationRepository _repository;

    public MarkAllNotificationsAsReadCommandHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
    {
        // Позначаємо всі сповіщення користувача як прочитані
        return await _repository.MarkAllAsReadAsync(request.UserId, cancellationToken);
    }
}
