using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class ApproveSellerRequestCommandHandler : IRequestHandler<ApproveSellerRequestCommand, Unit>
{
    private readonly ISellerRequestRepository _repository;

    public ApproveSellerRequestCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(ApproveSellerRequestCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Seller Request with ID {request.Id} not found.");

        await _repository.ApproveAsync(item.Id, request.UserId, cancellationToken);
        return Unit.Value;
    }
}


