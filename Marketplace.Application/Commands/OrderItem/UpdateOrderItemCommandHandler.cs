using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public class UpdateOrderItemCommandHandler : IRequestHandler<UpdateOrderItemCommand, Unit>
{
    private readonly IOrderItemRepository _repository;
    private readonly IMapper _mapper;

    public UpdateOrderItemCommandHandler(IOrderItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateOrderItemCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"OrderItem with ID {command.Id} not found.");

        item.Update(
            quantity: command.Quantity,
            priceCurrency: command.PriceCurrency != null ? (Currency)Enum.Parse(typeof(Currency), command.PriceCurrency) : null,
            priceAmount: command.PriceAmount != null ? decimal.Parse(command.PriceAmount) : null
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

