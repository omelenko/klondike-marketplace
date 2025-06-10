using AutoMapper;
using Marketplace.Application.Commands.Notification;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, Unit>
{
    private readonly INotificationRepository? _notificationRepository;
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public UpdateOrderCommandHandler(IOrderRepository repository, IMapper mapper, INotificationRepository? notificationRepository = null)
    {
        _repository = repository;
        _mapper = mapper;
        _notificationRepository = notificationRepository;
    }

    public async Task<Unit> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Order with ID {command.Id} not found.");

        if (item.Status != command.Status && _notificationRepository != null)
        {
            string oldOrderStatus = item.Status.ToString();
            string newOrderStatus = command.Status.ToString()!;
            var notification = new StoreNotificationCommand(
                item.CustomerId,
                "Змінено статус вашого замовлення!",
                "Вітання! Один з наших адміністраторів змінив статус вашого замолення з " + oldOrderStatus + " на " + newOrderStatus + ".");

            var notificationItem = _mapper.Map<Domain.Entities.Notification>(notification);
            await _notificationRepository.AddAsync(notificationItem, cancellationToken);
        }

        item.Update(
            totalPriceCurrency: command.TotalPriceCurrency != null ? (Currency)Enum.Parse(typeof(Currency), command.TotalPriceCurrency) : null,
            totalPriceAmount: command.TotalPriceAmount != null ? decimal.Parse(command.TotalPriceAmount) : null,
            orderStatus: command.Status,
            shippingAddressId: command.ShippingAddressId,
            shippingMethodId: command.ShippingMethodId
        );

        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

