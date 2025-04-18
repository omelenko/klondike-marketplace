using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public class DeletePaymentCommandHandler : IRequestHandler<DeletePaymentCommand, bool>
{
    private readonly IPaymentRepository _repository;

    public DeletePaymentCommandHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


