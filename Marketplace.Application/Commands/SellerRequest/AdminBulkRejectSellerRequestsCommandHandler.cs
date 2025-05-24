﻿﻿using MediatR;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.SellerRequest;

public class AdminBulkRejectSellerRequestsCommandHandler : IRequestHandler<AdminBulkRejectSellerRequestsCommand, int>
{
    private readonly ISellerRequestRepository _repository;

    public AdminBulkRejectSellerRequestsCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(AdminBulkRejectSellerRequestsCommand request, CancellationToken cancellationToken)
    {
        int rejectedCount = 0;

        try
        {
            // Отримуємо всі запити на роль продавця зі статусом "Pending"
            var pendingRequests = await _repository.GetAllAsync(
                filter: sr => sr.Status == Domain.Entities.RequestStatus.Pending && request.RequestIds.Contains(sr.Id),
                cancellationToken: cancellationToken);

            var pendingRequestsList = pendingRequests.ToList();
            if (!pendingRequestsList.Any())
            {
                return 0;
            }

            foreach (var sellerRequest in pendingRequestsList)
            {
                try
                {
                    // Відхиляємо запит
                    await _repository.RejectAsync(sellerRequest.Id, request.AdminId, request.Reason, cancellationToken);
                    rejectedCount++;
                }
                catch
                {
                    // Ігноруємо помилки для окремих запитів
                }
            }
        }
        catch
        {
            // Якщо виникла помилка, повертаємо кількість успішно відхилених запитів
        }

        return rejectedCount;
    }
}
