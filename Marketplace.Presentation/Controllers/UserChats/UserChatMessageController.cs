﻿using Marketplace.Application.Commands.Message;
using Marketplace.Application.Queries.Message;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserChats;

[ApiController]
[Route("api/users/me/chats/{chatId}/messages")]
[Authorize(Roles = "Buyer,Seller,SellerOwner")]
public class UserChatMessageController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserChatMessageController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromRoute] Guid chatId,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId().Value;

        // Створюємо запит для отримання повідомлень чату
        var query = new GetMessagesByChatQuery(
            chatId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<MessageResponse>>.SuccessWithData(response));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromRoute] Guid chatId,
        [FromBody] SendMessageCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо ChatId та UserId для команди
        var commandWithIds = command with { ChatId = chatId, UserId = userId };
        var messageId = await _mediator.Send(commandWithIds, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { id = messageId },
            "Повідомлення успішно надіслано."));
    }

    [HttpPut("{messageId}/read")]
    public async Task<IActionResult> MarkAsRead(
        [FromRoute] Guid chatId,
        [FromRoute] Guid messageId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new MarkMessageAsReadCommand(chatId, messageId, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Повідомлення успішно позначено як прочитане."))
            : NotFound(ApiResponse.Failure("Повідомлення не знайдено або ви не маєте доступу до нього."));
    }
}
