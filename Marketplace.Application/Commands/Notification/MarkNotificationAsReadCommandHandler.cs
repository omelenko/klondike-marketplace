﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Notification;

public class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, bool>
{
    private readonly INotificationRepository _repository;

    public MarkNotificationAsReadCommandHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо сповіщення за ID
        var notification = await _repository.GetByIdAsync(request.NotificationId, cancellationToken);
        
        // Перевіряємо, чи сповіщення існує і належить вказаному користувачу
        if (notification == null || notification.UserId != request.UserId)
            return false;
        
        // Якщо сповіщення вже прочитане, повертаємо true
        if (notification.IsRead)
            return true;
        
        // Позначаємо сповіщення як прочитане
        notification.MarkAsRead();
        
        // Зберігаємо зміни
        await _repository.UpdateAsync(notification, cancellationToken);
        
        return true;
    }
}
