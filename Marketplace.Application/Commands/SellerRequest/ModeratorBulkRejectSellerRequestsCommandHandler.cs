﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class ModeratorBulkRejectSellerRequestsCommandHandler : IRequestHandler<ModeratorBulkRejectSellerRequestsCommand, int>
{
    private readonly ISellerRequestRepository _repository;

    public ModeratorBulkRejectSellerRequestsCommandHandler(ISellerRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkRejectSellerRequestsCommand request, CancellationToken cancellationToken)
    {
        int rejectedCount = 0;

        try
        {
            // Отримуємо всі запити
            var sellerRequests = await _repository.GetAllAsync(
                filter: sr => request.RequestIds.Contains(sr.Id),
                cancellationToken: cancellationToken
            );

            // Відхиляємо кожен запит
            foreach (var sellerRequest in sellerRequests)
            {
                try
                {
                    await _repository.RejectAsync(sellerRequest.Id, request.ModeratorId, cancellationToken);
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
