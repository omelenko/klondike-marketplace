﻿using MediatR;
using Marketplace.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.SellerRequest;

/// <summary>
/// Обробник команди масового схвалення запитів на роль продавця
/// </summary>
public class AdminBulkApproveSellerRequestsCommandHandler : IRequestHandler<AdminBulkApproveSellerRequestsCommand, int>
{
    private readonly IMediator _mediator;
    private readonly ISellerRequestRepository _repository;
    private readonly ILogger<AdminBulkApproveSellerRequestsCommandHandler> _logger;

    public AdminBulkApproveSellerRequestsCommandHandler(
        IMediator mediator,
        ISellerRequestRepository repository,
        ILogger<AdminBulkApproveSellerRequestsCommandHandler> logger)
    {
        _mediator = mediator;
        _repository = repository;
        _logger = logger;
    }

    public async Task<int> Handle(AdminBulkApproveSellerRequestsCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting bulk approval of {Count} seller requests by admin {AdminId}",
            request.RequestIds.Count, request.AdminId);

        int approvedCount = 0;

        // Отримуємо всі запити для перевірки їх існування
        var sellerRequests = await _repository.GetAllAsync(
            filter: sr => request.RequestIds.Contains(sr.Id) && sr.Status == Domain.Entities.RequestStatus.Pending,
            cancellationToken: cancellationToken
        );

        var validRequestIds = sellerRequests.Select(sr => sr.Id).ToList();
        _logger.LogInformation("Found {ValidCount} valid pending requests out of {TotalCount} requested",
            validRequestIds.Count, request.RequestIds.Count);

        // Схвалюємо кожен запит окремо через існуючий handler
        foreach (var requestId in validRequestIds)
        {
            try
            {
                var approveCommand = new AdminApproveSellerRequestCommand(requestId, request.AdminId);
                var success = await _mediator.Send(approveCommand, cancellationToken);

                if (success)
                {
                    approvedCount++;
                    _logger.LogDebug("Successfully approved seller request {RequestId}", requestId);
                }
                else
                {
                    _logger.LogWarning("Failed to approve seller request {RequestId}", requestId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving seller request {RequestId} during bulk operation", requestId);
            }
        }

        _logger.LogInformation("Bulk approval completed. Successfully approved {ApprovedCount} out of {TotalCount} requests",
            approvedCount, validRequestIds.Count);

        return approvedCount;
    }

}
