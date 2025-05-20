﻿using Marketplace.Application.Commands.Notification;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public class InitiatePaymentCommandHandler : IRequestHandler<InitiatePaymentCommand, Guid>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly INotificationRepository _notificationRepository;

    public InitiatePaymentCommandHandler(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        INotificationRepository notificationRepository)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _notificationRepository = notificationRepository;
    }

    public async Task<Guid> Handle(InitiatePaymentCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи замовлення існує і належить користувачу
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null)
            throw new InvalidOperationException($"Замовлення з ID {request.OrderId} не знайдено.");

        if (order.CustomerId != request.UserId)
            throw new InvalidOperationException("Ви не можете ініціювати платіж для чужого замовлення.");

        // Перевіряємо, чи замовлення в статусі Pending
        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException("Платіж можна ініціювати тільки для замовлень у статусі 'Очікує оплати'.");

        // Створюємо новий платіж
        var payment = new Domain.Entities.Payment(
            request.OrderId,
            request.PaymentMethod,
            new Money(request.AmountAmount, request.AmountCurrency),
            PaymentStatus.Pending
        );

        // Зберігаємо платіж
        await _paymentRepository.AddAsync(payment, cancellationToken);

        // Створюємо повідомлення про ініціювання платежу
        var notification = new Domain.Entities.Notification(
            request.UserId,
            "Платіж ініційовано",
            $"Ваш платіж для замовлення #{order.Id} було успішно ініційовано. Очікуйте на підтвердження."
        );

        await _notificationRepository.AddAsync(notification, cancellationToken);

        return payment.Id;
    }
}
