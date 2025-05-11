using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class RejectSellerRequestCommandHandler : IRequestHandler<RejectSellerRequestCommand, Unit>
{
    private readonly ISellerRequestRepository _repository;

    public RejectSellerRequestCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(RejectSellerRequestCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Seller Request with ID {request.Id} not found.");

        await _repository.RejectAsync(item.Id, request.UserId, cancellationToken);
        return Unit.Value;
    }
}


