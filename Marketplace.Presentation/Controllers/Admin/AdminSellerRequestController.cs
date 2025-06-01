﻿﻿using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Queries.SellerRequest;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/seller-requests")]
[Authorize(Roles = "Admin,Moderator")]
public class AdminSellerRequestController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminSellerRequestController(IMediator mediator)
    {
        _mediator = mediator;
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
        Console.WriteLine($"🌐 AdminSellerRequestController.GetAll called with filter='{filter}', status='{status}', page={page}, pageSize={pageSize}");

        var query = new GetAllSellerRequestQuery(
            filter,
            status,
            orderBy,
            descending,
            page,
            pageSize);

        Console.WriteLine($"🌐 Sending query to mediator: {query}");
        var response = await _mediator.Send(query, cancellationToken);
        Console.WriteLine($"🌐 Mediator returned response with {response.Data?.Count() ?? 0} items");

        var apiResponse = ApiResponse<PaginatedResponse<DetailedSellerRequestResponse>>.SuccessWithData(response);
        Console.WriteLine($"🌐 Returning API response: {System.Text.Json.JsonSerializer.Serialize(apiResponse)}");

        return Ok(apiResponse);
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingSellerRequests(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPendingSellerRequestsQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<DetailedSellerRequestResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetSellerRequestQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<SellerRequestResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено."));
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveSellerRequest([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Use appropriate command based on user role
        if (IsAdmin())
        {
            var command = new AdminApproveSellerRequestCommand(id, userId);
            var result = await _mediator.Send(command, cancellationToken);
            return result
                ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно схвалено."))
                : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути схвалений."));
        }
        else if (IsModerator())
        {
            var command = new ModeratorApproveSellerRequestCommand(id, userId);
            var result = await _mediator.Send(command, cancellationToken);
            return result
                ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно схвалено."))
                : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути схвалений."));
        }

        return Forbid("Недостатньо прав для виконання цієї операції.");
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectSellerRequest(
        [FromRoute] Guid id,
        [FromBody] RejectSellerRequestCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Use appropriate command based on user role
        if (IsAdmin())
        {
            var adminCommand = new AdminRejectSellerRequestCommand(
                id,
                userId,
                command.Reason);
            var result = await _mediator.Send(adminCommand, cancellationToken);
            return result
                ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно відхилено."))
                : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути відхилений."));
        }
        else if (IsModerator())
        {
            var moderatorCommand = new ModeratorRejectSellerRequestCommand(id, userId);
            var result = await _mediator.Send(moderatorCommand, cancellationToken);
            return result
                ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно відхилено."))
                : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути відхилений."));
        }

        return Forbid("Недостатньо прав для виконання цієї операції.");
    }

    [HttpPost("bulk-approve")]
    public async Task<IActionResult> BulkApproveSellerRequests(
        [FromBody] BulkSellerRequestCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Use appropriate command based on user role
        if (IsAdmin())
        {
            var adminCommand = new AdminBulkApproveSellerRequestsCommand(command.Ids, userId);
            var result = await _mediator.Send(adminCommand, cancellationToken);
            return Ok(ApiResponse<object>.SuccessWithData(
                new { approvedCount = result },
                $"Успішно схвалено {result} запитів на роль продавця."));
        }
        else if (IsModerator())
        {
            var moderatorCommand = new ModeratorBulkApproveSellerRequestsCommand(command.Ids, userId);
            var result = await _mediator.Send(moderatorCommand, cancellationToken);
            return Ok(ApiResponse<object>.SuccessWithData(
                new { approvedCount = result },
                $"Успішно схвалено {result} запитів на роль продавця."));
        }

        return Forbid("Недостатньо прав для виконання цієї операції.");
    }

    [HttpPost("bulk-reject")]
    public async Task<IActionResult> BulkRejectSellerRequests(
        [FromBody] BulkSellerRequestCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Use appropriate command based on user role
        if (IsAdmin())
        {
            var adminCommand = new AdminBulkRejectSellerRequestsCommand(command.Ids, userId, null);
            var result = await _mediator.Send(adminCommand, cancellationToken);
            return Ok(ApiResponse<object>.SuccessWithData(
                new { rejectedCount = result },
                $"Успішно відхилено {result} запитів на роль продавця."));
        }
        else if (IsModerator())
        {
            var moderatorCommand = new ModeratorBulkRejectSellerRequestsCommand(command.Ids, userId);
            var result = await _mediator.Send(moderatorCommand, cancellationToken);
            return Ok(ApiResponse<object>.SuccessWithData(
                new { rejectedCount = result },
                $"Успішно відхилено {result} запитів на роль продавця."));
        }

        return Forbid("Недостатньо прав для виконання цієї операції.");
    }
}

public record RejectSellerRequestCommand(string? Reason);
public record BulkSellerRequestCommand(List<Guid> Ids);
