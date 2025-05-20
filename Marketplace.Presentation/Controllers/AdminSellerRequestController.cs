﻿﻿using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Queries.SellerRequest;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/admin/seller-requests")]
[Authorize(Policy = "AdminOnly")]
public class AdminSellerRequestController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminSellerRequestController> _logger;

    public AdminSellerRequestController(IMediator mediator, ILogger<AdminSellerRequestController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? filter = null,
        [FromQuery] string? status = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // If status is provided, include it in the filter
            string combinedFilter = filter ?? "";
            if (!string.IsNullOrEmpty(status))
            {
                combinedFilter = string.IsNullOrEmpty(combinedFilter)
                    ? $"status:{status}"
                    : $"{combinedFilter} status:{status}";
            }

            var query = new GetAllSellerRequestQuery(combinedFilter, orderBy, descending, page, pageSize);
            var response = await _mediator.Send(query, cancellationToken);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seller requests");
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving seller requests" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetSellerRequestQuery(id);
            var response = await _mediator.Send(query, cancellationToken);

            if (response == null)
                return NotFound(new { success = false, message = $"Seller request with ID {id} not found" });

            return Ok(new { success = true, request = response });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seller request {Id}", id);
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving the seller request" });
        }
    }

    [HttpPut("approve/{id}")]
    public async Task<IActionResult> Approve([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        try
        {
            // Get the current user ID (admin)
            var adminId = GetCurrentUserId();
            if (adminId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User ID not found or invalid" });
            }

            // First check if the request exists and is in a valid state
            var query = new GetSellerRequestQuery(id);
            var request = await _mediator.Send(query, cancellationToken);

            if (request == null)
                return NotFound(new { success = false, message = $"Seller request with ID {id} not found" });

            if (request.Status != Domain.Entities.RequestStatus.Pending)
                return BadRequest(new { success = false, message = $"Cannot approve seller request with status {request.Status}" });

            // Approve the request
            var command = new ApproveSellerRequestCommand(id, adminId);
            await _mediator.Send(command, cancellationToken);

            // Get the updated request
            var updatedRequest = await _mediator.Send(query, cancellationToken);

            return Ok(new { success = true, request = updatedRequest });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving seller request {Id}", id);
            return StatusCode(500, new { success = false, message = "An error occurred while approving the seller request" });
        }
    }

    [HttpPut("reject/{id}")]
    public async Task<IActionResult> Reject([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        try
        {
            // Get the current user ID (admin)
            var adminId = GetCurrentUserId();
            if (adminId == Guid.Empty)
            {
                return Unauthorized(new { success = false, message = "User ID not found or invalid" });
            }

            // First check if the request exists and is in a valid state
            var query = new GetSellerRequestQuery(id);
            var request = await _mediator.Send(query, cancellationToken);

            if (request == null)
                return NotFound(new { success = false, message = $"Seller request with ID {id} not found" });

            if (request.Status != Domain.Entities.RequestStatus.Pending)
                return BadRequest(new { success = false, message = $"Cannot reject seller request with status {request.Status}" });

            // Reject the request
            var command = new RejectSellerRequestCommand(id, adminId);
            await _mediator.Send(command, cancellationToken);

            // Get the updated request
            var updatedRequest = await _mediator.Send(query, cancellationToken);

            return Ok(new { success = true, request = updatedRequest });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting seller request {Id}", id);
            return StatusCode(500, new { success = false, message = "An error occurred while rejecting the seller request" });
        }
    }

    private Guid GetCurrentUserId()
    {
        // Get the user ID from the claims
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "userId");
        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid userId))
        {
            return userId;
        }

        // If we can't get the user ID from claims, return an empty GUID
        return Guid.Empty;
    }
}
