using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Queries.SellerRequest;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Moderators;

[ApiController]
[Route("api/moderators/seller-requests")]
[Authorize(Roles = "Admin, Moderator")]
public class ModeratorSellerRequestController : BasicApiController
{
    private readonly IMediator _mediator;

    public ModeratorSellerRequestController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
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
        var userId = GetCurrentUserId().Value;

        var command = new ModeratorApproveSellerRequestCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно схвалено."))
            : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути схвалений."));
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectSellerRequest([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new ModeratorRejectSellerRequestCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно відхилено."))
            : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути відхилений."));
    }

    [HttpPost("bulk-approve")]
    public async Task<IActionResult> BulkApproveSellerRequests(
        [FromBody] ModeratorBulkApproveSellerRequestsCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var commandWithModeratorId = command with { ModeratorId = userId };
        var result = await _mediator.Send(commandWithModeratorId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { approvedCount = result },
            $"Успішно схвалено {result} запитів на роль продавця."));
    }

    [HttpPost("bulk-reject")]
    public async Task<IActionResult> BulkRejectSellerRequests(
        [FromBody] ModeratorBulkRejectSellerRequestsCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var commandWithModeratorId = command with { ModeratorId = userId };
        var result = await _mediator.Send(commandWithModeratorId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { rejectedCount = result },
            $"Успішно відхилено {result} запитів на роль продавця."));
    }
}
