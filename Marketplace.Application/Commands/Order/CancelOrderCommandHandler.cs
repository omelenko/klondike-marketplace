﻿using AutoMapper;
using Marketplace.Application.Commands.Notification;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly IMapper _mapper;

    public CancelOrderCommandHandler(
        IOrderRepository orderRepository,
        INotificationRepository notificationRepository,
        IMapper mapper)
    {
        _orderRepository = orderRepository;
        _notificationRepository = notificationRepository;
        _mapper = mapper;
    }

    public async Task<bool> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо замовлення за ID
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        // Перевіряємо, чи замовлення існує і належить вказаному користувачу
        if (order == null || order.CustomerId != request.UserId)
            return false;

        // Перевіряємо, чи можна скасувати замовлення (тільки якщо воно в статусі Pending)
        if (order.Status != OrderStatus.Pending)
            return false;

        // Змінюємо статус замовлення на Cancelled
        order.UpdateOrderStatus(OrderStatus.Cancelled);

        // Зберігаємо зміни
        await _orderRepository.UpdateAsync(order, cancellationToken);

        // Створюємо повідомлення про скасування замовлення
        var notification = new StoreNotificationCommand(
            request.UserId,
            "Замовлення скасовано",
            $"Ваше замовлення #{order.Id} було успішно скасовано."
        );

        var notificationEntity = _mapper.Map<Domain.Entities.Notification>(notification);
        await _notificationRepository.AddAsync(notificationEntity, cancellationToken);

        return true;
    }
}
