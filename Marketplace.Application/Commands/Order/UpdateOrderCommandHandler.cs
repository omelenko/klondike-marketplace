using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, Unit>
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public UpdateOrderCommandHandler(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id);
        if (item == null)
            throw new InvalidOperationException($"Order with ID {command.Id} not found.");

        item.Update(
            totalPriceCurrency: command.TotalPriceCurrency != null ? (Currency)Enum.Parse(typeof(Currency), command.TotalPriceCurrency) : null,
            totalPriceAmount: command.TotalPriceAmount != null ? decimal.Parse(command.TotalPriceAmount) : null,
            shippingAddressId: command.ShippingAddressId,
            shippingMethodId: command.ShippingMethodId
        );


        await _repository.UpdateAsync(item);
        return Unit.Value;
    }
}

