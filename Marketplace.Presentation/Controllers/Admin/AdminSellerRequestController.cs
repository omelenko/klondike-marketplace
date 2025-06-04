using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Queries.SellerRequest;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

/// <summary>
/// Контролер для управління запитами на роль продавця адміністраторами та модераторами
/// </summary>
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

    /// <summary>
    /// Перевіряє, чи має поточний користувач права на управління запитами продавців
    /// </summary>
    private IActionResult? CheckPermissions()
    {
        if (!IsAdmin() && !IsModerator())
        {
            return Forbid("Недостатньо прав для виконання цієї операції.");
        }
        return null;
    }

    /// <summary>
    /// Отримати всі запити на роль продавця з фільтрацією та пагінацією
    /// </summary>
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
        var query = new GetAllSellerRequestQuery(
            filter,
            status,
            orderBy,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<DetailedSellerRequestResponse>>.SuccessWithData(response));
    }

    /// <summary>
    /// Отримати тільки очікуючі запити на роль продавця
    /// </summary>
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

    /// <summary>
    /// Отримати конкретний запит на роль продавця за ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetSellerRequestQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<SellerRequestResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено."));
    }

    /// <summary>
    /// Схвалити запит на роль продавця
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveSellerRequest([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var permissionCheck = CheckPermissions();
        if (permissionCheck != null) return permissionCheck;

        var userId = GetCurrentUserId()!.Value;
        var command = new AdminApproveSellerRequestCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно схвалено."))
            : BadRequest(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути схвалений."));
    }

    /// <summary>
    /// Відхилити запит на роль продавця
    /// </summary>
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectSellerRequest(
        [FromRoute] Guid id,
        [FromBody] RejectSellerRequestCommand command,
        CancellationToken cancellationToken)
    {
        var permissionCheck = CheckPermissions();
        if (permissionCheck != null) return permissionCheck;

        var userId = GetCurrentUserId()!.Value;
        var adminCommand = new AdminRejectSellerRequestCommand(id, userId, command.Reason);
        var result = await _mediator.Send(adminCommand, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Запит на роль продавця успішно відхилено."))
            : BadRequest(ApiResponse.Failure("Запит на роль продавця не знайдено або не може бути відхилений."));
    }

    /// <summary>
    /// Масове схвалення запитів на роль продавця
    /// </summary>
    [HttpPost("bulk-approve")]
    public async Task<IActionResult> BulkApproveSellerRequests(
        [FromBody] BulkSellerRequestCommand command,
        CancellationToken cancellationToken)
    {
        var permissionCheck = CheckPermissions();
        if (permissionCheck != null) return permissionCheck;

        var userId = GetCurrentUserId()!.Value;
        var adminCommand = new AdminBulkApproveSellerRequestsCommand(command.Ids, userId);
        var result = await _mediator.Send(adminCommand, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { approvedCount = result },
            $"Успішно схвалено {result} запитів на роль продавця."));
    }

    /// <summary>
    /// Масове відхилення запитів на роль продавця
    /// </summary>
    [HttpPost("bulk-reject")]
    public async Task<IActionResult> BulkRejectSellerRequests(
        [FromBody] BulkRejectSellerRequestCommand command,
        CancellationToken cancellationToken)
    {
        var permissionCheck = CheckPermissions();
        if (permissionCheck != null) return permissionCheck;

        var userId = GetCurrentUserId()!.Value;
        var adminCommand = new AdminBulkRejectSellerRequestsCommand(command.Ids, userId, command.Reason);
        var result = await _mediator.Send(adminCommand, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { rejectedCount = result },
            $"Успішно відхилено {result} запитів на роль продавця."));
    }
}

/// <summary>
/// Команда для відхилення запиту на роль продавця
/// </summary>
public record RejectSellerRequestCommand(string? Reason);

/// <summary>
/// Команда для масових операцій з запитами на роль продавця
/// </summary>
public record BulkSellerRequestCommand(List<Guid> Ids);

/// <summary>
/// Команда для масового відхилення запитів на роль продавця
/// </summary>
public record BulkRejectSellerRequestCommand(List<Guid> Ids, string? Reason);
