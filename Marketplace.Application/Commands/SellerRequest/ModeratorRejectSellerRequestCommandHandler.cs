﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class ModeratorRejectSellerRequestCommandHandler : IRequestHandler<ModeratorRejectSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;

    public ModeratorRejectSellerRequestCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorRejectSellerRequestCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
            if (sellerRequest == null)
                return false;

            await _repository.RejectAsync(request.RequestId, request.ModeratorId, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
