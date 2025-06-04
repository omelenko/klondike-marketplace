using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class ModeratorBulkApproveSellerRequestsCommandHandler : IRequestHandler<ModeratorBulkApproveSellerRequestsCommand, int>
{
    private readonly IMediator _mediator;

    public ModeratorBulkApproveSellerRequestsCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<int> Handle(ModeratorBulkApproveSellerRequestsCommand request, CancellationToken cancellationToken)
    {
        // Модератор використовує ту саму логіку, що й адміністратор
        var adminCommand = new AdminBulkApproveSellerRequestsCommand(request.RequestIds, request.ModeratorId);
        return await _mediator.Send(adminCommand, cancellationToken);
    }
}
