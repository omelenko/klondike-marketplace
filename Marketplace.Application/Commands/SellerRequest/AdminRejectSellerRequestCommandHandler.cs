﻿using MediatR;
using Marketplace.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.SellerRequest;

/// <summary>
/// Обробник команди відхилення запиту на роль продавця адміністратором або модератором
/// </summary>
public class AdminRejectSellerRequestCommandHandler : IRequestHandler<AdminRejectSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;
    private readonly ILogger<AdminRejectSellerRequestCommandHandler> _logger;

    public AdminRejectSellerRequestCommandHandler(
        ISellerRequestRepository repository,
        ILogger<AdminRejectSellerRequestCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<bool> Handle(AdminRejectSellerRequestCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Attempting to reject seller request {RequestId} by admin {AdminId}",
                request.RequestId, request.AdminId);

            // Отримуємо запит на роль продавця
            var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
            if (sellerRequest == null)
            {
                _logger.LogWarning("Seller request {RequestId} not found", request.RequestId);
                return false;
            }

            // Перевіряємо, чи можна відхилити запит
            if (sellerRequest.Status != Domain.Entities.RequestStatus.Pending)
            {
                _logger.LogWarning("Seller request {RequestId} cannot be rejected. Current status: {Status}",
                    request.RequestId, sellerRequest.Status);
                return false;
            }

            // Відхиляємо запит
            await _repository.RejectAsync(request.RequestId, request.AdminId, request.Reason, cancellationToken);

            _logger.LogInformation("Successfully rejected seller request {RequestId}", request.RequestId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting seller request {RequestId}", request.RequestId);
            return false;
        }
    }
}
