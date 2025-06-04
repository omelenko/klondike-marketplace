﻿using MediatR;
using Marketplace.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.SellerRequest;

/// <summary>
/// Обробник команди масового відхилення запитів на роль продавця
/// </summary>
public class AdminBulkRejectSellerRequestsCommandHandler : IRequestHandler<AdminBulkRejectSellerRequestsCommand, int>
{
    private readonly IMediator _mediator;
    private readonly ISellerRequestRepository _repository;
    private readonly ILogger<AdminBulkRejectSellerRequestsCommandHandler> _logger;

    public AdminBulkRejectSellerRequestsCommandHandler(
        IMediator mediator,
        ISellerRequestRepository repository,
        ILogger<AdminBulkRejectSellerRequestsCommandHandler> logger)
    {
        _mediator = mediator;
        _repository = repository;
        _logger = logger;
    }

    public async Task<int> Handle(AdminBulkRejectSellerRequestsCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting bulk rejection of {Count} seller requests by admin {AdminId}",
            request.RequestIds.Count, request.AdminId);

        int rejectedCount = 0;

        // Отримуємо всі запити зі статусом "Pending"
        var pendingRequests = await _repository.GetAllAsync(
            filter: sr => sr.Status == Domain.Entities.RequestStatus.Pending && request.RequestIds.Contains(sr.Id),
            cancellationToken: cancellationToken);

        var validRequestIds = pendingRequests.Select(sr => sr.Id).ToList();
        _logger.LogInformation("Found {ValidCount} valid pending requests out of {TotalCount} requested",
            validRequestIds.Count, request.RequestIds.Count);

        if (!validRequestIds.Any())
        {
            _logger.LogWarning("No valid pending requests found for bulk rejection");
            return 0;
        }

        // Відхиляємо кожен запит окремо через існуючий handler
        foreach (var requestId in validRequestIds)
        {
            try
            {
                var rejectCommand = new AdminRejectSellerRequestCommand(requestId, request.AdminId, request.Reason);
                var success = await _mediator.Send(rejectCommand, cancellationToken);

                if (success)
                {
                    rejectedCount++;
                    _logger.LogDebug("Successfully rejected seller request {RequestId}", requestId);
                }
                else
                {
                    _logger.LogWarning("Failed to reject seller request {RequestId}", requestId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting seller request {RequestId} during bulk operation", requestId);
            }
        }

        _logger.LogInformation("Bulk rejection completed. Successfully rejected {RejectedCount} out of {TotalCount} requests",
            rejectedCount, validRequestIds.Count);

        return rejectedCount;
    }
}
