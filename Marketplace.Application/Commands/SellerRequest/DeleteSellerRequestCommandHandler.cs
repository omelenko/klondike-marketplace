using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class DeleteSellerRequestCommandHandler : IRequestHandler<DeleteSellerRequestCommand, Unit>
{
    private readonly ISellerRequestRepository _repository;

    public DeleteSellerRequestCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteSellerRequestCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Seller Request with ID {request.Id} not found.");

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return Unit.Value;
    }
}


