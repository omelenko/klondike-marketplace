﻿﻿using MediatR;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Commands.SellerRequest;

public class AdminRejectSellerRequestCommandHandler : IRequestHandler<AdminRejectSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;

    public AdminRejectSellerRequestCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(AdminRejectSellerRequestCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Отримуємо запит на роль продавця
            var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
            if (sellerRequest == null)
            {
                return false;
            }

            // Відхиляємо запит
            await _repository.RejectAsync(request.RequestId, request.AdminId, request.Reason, cancellationToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
