using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public class DeleteShippingMethodCommandHandler : IRequestHandler<DeleteShippingMethodCommand, bool>
{
    private readonly IShippingMethodRepository _repository;

    public DeleteShippingMethodCommandHandler(IShippingMethodRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteShippingMethodCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


