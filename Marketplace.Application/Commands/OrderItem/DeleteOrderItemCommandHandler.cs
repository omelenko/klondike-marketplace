using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.OrderItem;

public class DeleteOrderItemCommandHandler : IRequestHandler<DeleteOrderItemCommand, bool>
{
    private readonly IOrderItemRepository _repository;

    public DeleteOrderItemCommandHandler(IOrderItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteOrderItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


