using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public class UpdateShippingMethodCommandHandler : IRequestHandler<UpdateShippingMethodCommand, Unit>
{
    private readonly IShippingMethodRepository _repository;
    private readonly IMapper _mapper;

    public UpdateShippingMethodCommandHandler(IShippingMethodRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateShippingMethodCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"ShippingMethod with ID {command.Id} not found.");

        item.Update(
            priceAmount: command.PriceAmount != null ? decimal.Parse(command.PriceAmount) : null,
            priceCurrency: command.PriceCurrency != null ? (Currency)Enum.Parse(typeof(Currency), command.PriceCurrency) : null,
            estimatedDays: command.EstimatedDays,
            name: command.Name
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

