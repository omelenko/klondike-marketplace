using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public class UpdatePaymentCommandHandler : IRequestHandler<UpdatePaymentCommand, Unit>
{
    private readonly IPaymentRepository _repository;
    private readonly IMapper _mapper;

    public UpdatePaymentCommandHandler(IPaymentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdatePaymentCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Payment with ID {command.Id} not found.");

        item.Update(
        paymentAmountCurrency: command.AmountCurrency != null ? (Currency)Enum.Parse(typeof(Currency), command.AmountCurrency) : null,
        paymentAmountAmount: command.AmountAmount != null ? decimal.Parse(command.AmountAmount) : null,
        paymentMethod: command.PaymentMethod,
        status: command.Status
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

