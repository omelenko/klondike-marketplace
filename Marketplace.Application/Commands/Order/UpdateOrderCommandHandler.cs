using AutoMapper;
using Marketplace.Application.Commands.Notification;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Commands.Order;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, UpdateOrderResponse>
{
    private readonly INotificationRepository? _notificationRepository;
    private readonly IOrderRepository _repository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IMapper _mapper;
    private readonly IEmailService? _emailService;
    private readonly IUserRepository _userRepository;

    public UpdateOrderCommandHandler(
        IOrderRepository repository,
        IPaymentRepository paymentRepository,
        IProductRepository productRepository,
        IOrderItemRepository orderItemRepository,
        IMapper mapper,
        IUserRepository userRepository,
        INotificationRepository? notificationRepository = null,
        IEmailService? emailService = null)
    {
        _repository = repository;
        _paymentRepository = paymentRepository;
        _productRepository = productRepository;
        _orderItemRepository = orderItemRepository;
        _mapper = mapper;
        _userRepository = userRepository;
        _notificationRepository = notificationRepository;
        _emailService = emailService;
    }

    public async Task<UpdateOrderResponse> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
            if (item == null)
            {
                return new UpdateOrderResponse
                {
                    Success = false,
                    Message = "Order not found",
                    OrderId = command.Id
                };
            }

            // Send notification if status changed
            if (command.Status.HasValue && item.Status != command.Status)
            {
                string oldOrderStatus = GetOrderStatusDisplayName(item.Status);
                string newOrderStatus = GetOrderStatusDisplayName(command.Status.Value);

                // Create in-app notification
                if (_notificationRepository != null)
                {
                    var notification = new StoreNotificationCommand(
                        item.CustomerId,
                        "Змінено статус вашого замовлення!",
                        "Вітання! Один з наших адміністраторів змінив статус вашого замолення з " + oldOrderStatus + " на " + newOrderStatus + ".");

                    var notificationItem = _mapper.Map<Domain.Entities.Notification>(notification);
                    await _notificationRepository.AddAsync(notificationItem, cancellationToken);
                }

                // Send email notification
                if (_emailService != null)
                {
                    try
                    {
                        var user = await _userRepository.GetByIdAsync(item.CustomerId, cancellationToken);
                        if (user != null && user.EmailConfirmed)
                        {
                            var emailSubject = "Оновлення статусу замовлення";
                            var emailBody = CreateOrderStatusEmailBody(item.Id, oldOrderStatus, newOrderStatus);

                            await _emailService.SendEmailAsync(
                                user.Email.Value,
                                emailSubject,
                                emailBody,
                                cancellationToken);
                        }
                    }
                    catch (Exception)
                    {
                        // Ігноруємо помилку email, але не перериваємо процес оновлення
                        // В production середовищі тут можна додати логування помилки
                    }
                }
            }

            // Update order properties
            if (command.Status.HasValue)
            {
                item.Status = command.Status.Value;
            }

            // Update payment status if provided
            if (command.PaymentStatus.HasValue)
            {
                var payment = await _paymentRepository.GetByOrderIdAsync(command.Id, cancellationToken);
                if (payment != null)
                {
                    payment.UpdateStatus(command.PaymentStatus.Value);
                    payment.UpdatedAt = DateTime.UtcNow;
                    await _paymentRepository.UpdateAsync(payment, cancellationToken);
                }
                else
                {
                    // If no payment exists, we could create one or log this situation
                    // For now, we'll just continue without error
                    Console.WriteLine($"Warning: No payment found for order {command.Id} when trying to update payment status");
                }
            }

            // Update order notes if provided
            if (!string.IsNullOrEmpty(command.Notes))
            {
                item.UpdateNotes(command.Notes);
            }

            await _repository.UpdateAsync(item, cancellationToken);

            // Update product sales if order is delivered and payment is completed
            await UpdateProductSalesIfNeeded(item, cancellationToken);

            return new UpdateOrderResponse
            {
                Success = true,
                Message = "Order updated successfully",
                OrderId = item.Id
            };
        }
        catch (Exception ex)
        {
            return new UpdateOrderResponse
            {
                Success = false,
                Message = $"Error updating order: {ex.Message}",
                OrderId = command.Id
            };
        }
    }

    private static string GetOrderStatusDisplayName(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Processing => "Обробляється",
            OrderStatus.Pending => "Очікує обробки",
            OrderStatus.Shipped => "Відправлено",
            OrderStatus.Delivered => "Доставлено",
            OrderStatus.Cancelled => "Скасовано",
            _ => status.ToString()
        };
    }

    private static string CreateOrderStatusEmailBody(Guid orderId, string oldStatus, string newStatus)
    {
        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #2c3e50; border-bottom: 2px solid #3498db; padding-bottom: 10px;'>
                        Оновлення статусу замовлення
                    </h2>

                    <p>Вітаємо!</p>

                    <p>Статус вашого замовлення <strong>#{orderId}</strong> було змінено:</p>

                    <div style='background-color: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                        <p style='margin: 0;'>
                            <strong>Попередній статус:</strong> <span style='color: #e74c3c;'>{oldStatus}</span><br>
                            <strong>Новий статус:</strong> <span style='color: #27ae60;'>{newStatus}</span>
                        </p>
                    </div>

                    <p>Ви можете переглянути деталі замовлення в особистому кабінеті на нашому сайті.</p>

                    <p style='margin-top: 30px;'>
                        З повагою,<br>
                        <strong>Команда Marketplace</strong>
                    </p>

                    <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    <p style='font-size: 12px; color: #666; text-align: center;'>
                        Це автоматичне повідомлення. Будь ласка, не відповідайте на цей email.
                    </p>
                </div>
            </body>
            </html>";
    }

    private async Task UpdateProductSalesIfNeeded(Domain.Entities.Order order, CancellationToken cancellationToken)
    {
        // Check if order is delivered
        if (order.Status != OrderStatus.Delivered)
            return;

        // Check if payment is completed
        var payment = await _paymentRepository.GetByOrderIdAsync(order.Id, cancellationToken);
        if (payment == null || payment.Status != PaymentStatus.Completed)
            return;

        // Get order items for this order
        var orderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => oi.OrderId == order.Id,
            cancellationToken: cancellationToken);

        if (!orderItems.Any())
            return;

        // Update sales for each product in the order
        foreach (var orderItem in orderItems)
        {
            var product = await _productRepository.GetByIdAsync(orderItem.ProductId, cancellationToken);
            if (product != null)
            {
                // Calculate total sales for this product from all completed orders
                var allCompletedOrderItems = await GetCompletedOrderItemsForProduct(product.Id, cancellationToken);
                var totalSales = allCompletedOrderItems.Sum(oi => oi.Quantity);

                // Update product sales
                product.UpdateSales((uint)totalSales);
                await _productRepository.UpdateAsync(product, cancellationToken);
            }
        }
    }

    private async Task<List<Domain.Entities.OrderItem>> GetCompletedOrderItemsForProduct(Guid productId, CancellationToken cancellationToken)
    {
        // Get all order items for this product
        var allOrderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => oi.ProductId == productId,
            cancellationToken: cancellationToken,
            includes: oi => oi.Order);

        var completedOrderItems = new List<Domain.Entities.OrderItem>();

        foreach (var orderItem in allOrderItems)
        {
            // Check if order is delivered
            if (orderItem.Order?.Status == OrderStatus.Delivered)
            {
                // Check if payment is completed
                var payment = await _paymentRepository.GetByOrderIdAsync(orderItem.Order.Id, cancellationToken);
                if (payment?.Status == PaymentStatus.Completed)
                {
                    completedOrderItems.Add(orderItem);
                }
            }
        }

        return completedOrderItems;
    }
}

