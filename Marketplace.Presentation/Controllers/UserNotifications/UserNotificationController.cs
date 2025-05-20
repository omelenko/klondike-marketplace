﻿using Marketplace.Application.Commands.Notification;
using Marketplace.Application.Queries.Notification;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserNotifications;

[ApiController]
[Route("api/users/me/notifications")]
[Authorize(Roles = "Buyer,Seller,SellerOwner")]
public class UserNotificationController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserNotificationController(IMediator mediator)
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
        var userId = GetCurrentUserId().Value;

        // Отримуємо сповіщення поточного користувача
        var query = new GetNotificationsByUserIdQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<NotificationResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetUserNotificationQuery(id, userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<NotificationResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Сповіщення не знайдено або воно не належить вам."));
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new MarkNotificationAsReadCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Сповіщення успішно позначено як прочитане."))
            : NotFound(ApiResponse.Failure("Сповіщення не знайдено або воно не належить вам."));
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new MarkAllNotificationsAsReadCommand(userId);
        var count = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { count },
            count > 0
                ? $"Успішно позначено {count} сповіщень як прочитані."
                : "Немає непрочитаних сповіщень."));
    }
}
