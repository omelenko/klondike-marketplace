using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;
using System.Linq;

namespace Marketplace.Application.Commands.Order;

public class UpdateOrderWithItemsCommandHandler : IRequestHandler<UpdateOrderWithItemsCommand, UpdateOrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderNoteRepository _orderNoteRepository;

    public UpdateOrderWithItemsCommandHandler(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IPaymentRepository paymentRepository,
        IOrderNoteRepository orderNoteRepository)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _paymentRepository = paymentRepository;
        _orderNoteRepository = orderNoteRepository;
    }

    public async Task<UpdateOrderResponse> Handle(UpdateOrderWithItemsCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderRepository.GetByIdAsync(command.Id, cancellationToken);
            if (order == null)
            {
                return new UpdateOrderResponse
                {
                    Success = false,
                    Message = "Order not found",
                    OrderId = command.Id
                };
            }

            // Update order properties
            if (command.Status.HasValue)
            {
                order.Status = command.Status.Value;
            }

            // Update payment status if provided
            if (command.PaymentStatus.HasValue)
            {
                var payment = await _paymentRepository.GetByOrderIdAsync(command.Id, cancellationToken);
                if (payment != null)
                {
                    payment.UpdateStatus(command.PaymentStatus.Value);
                    await _paymentRepository.UpdateAsync(payment, cancellationToken);
                }
            }

            // Update order notes if provided (allow empty string to clear notes)
            if (command.Notes != null)
            {
                order.UpdateNotes(command.Notes);
            }

            // Update postal code if provided
            if (!string.IsNullOrEmpty(command.PostalCode))
            {
                order.UpdatePostalCode(command.PostalCode);
            }

            // Update shipping method if provided
            if (command.ShippingMethodId.HasValue)
            {
                order.UpdateShippingMethodId(command.ShippingMethodId.Value);
            }

            // Update order items if provided
            if (command.Items != null && command.Items.Any())
            {
                foreach (var itemDto in command.Items)
                {
                    var orderItem = await _orderItemRepository.GetByIdAsync(itemDto.Id, cancellationToken);
                    if (orderItem != null)
                    {
                        // Update quantity and price if provided
                        Currency? currency = null;
                        if (!string.IsNullOrEmpty(itemDto.PriceCurrency))
                        {
                            if (Enum.TryParse<Currency>(itemDto.PriceCurrency, out var parsedCurrency))
                            {
                                currency = parsedCurrency;
                            }
                        }

                        // Validate quantity is positive
                        if (itemDto.Quantity <= 0)
                        {
                            return new UpdateOrderResponse
                            {
                                Success = false,
                                Message = $"Quantity must be greater than 0 for item {itemDto.Id}",
                                OrderId = command.Id
                            };
                        }

                        orderItem.Update(
                            quantity: (uint)itemDto.Quantity,
                            priceCurrency: currency,
                            priceAmount: itemDto.PriceAmount
                        );

                        await _orderItemRepository.UpdateAsync(orderItem, cancellationToken);
                    }
                }

                // Recalculate order total after updating items
                var allOrderItems = await _orderItemRepository.GetAllAsync(
                    filter: oi => oi.OrderId == command.Id,
                    cancellationToken: cancellationToken);

                if (allOrderItems.Any())
                {
                    // Calculate new total: sum of all (price × quantity)
                    var totalAmount = allOrderItems.Sum(oi => oi.Price.Amount * oi.Quantity);
                    var firstItemCurrency = allOrderItems.First().Price.Currency;

                    // Update order total price
                    order.UpdateTotalPrice(new Money(totalAmount, firstItemCurrency));

                    // Save the updated order
                    await _orderRepository.UpdateAsync(order, cancellationToken);
                }
            }

            await _orderRepository.UpdateAsync(order, cancellationToken);

            return new UpdateOrderResponse
            {
                Success = true,
                Message = "Order updated successfully",
                OrderId = order.Id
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
}
