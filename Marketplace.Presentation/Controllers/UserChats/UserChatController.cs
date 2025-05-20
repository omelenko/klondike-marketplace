﻿using Marketplace.Application.Commands.Chat;
using Marketplace.Application.Queries.Chat;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserChats;

[ApiController]
[Route("api/users/me/chats")]
[Authorize(Roles = "Buyer,Seller,SellerOwner")]
public class UserChatController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserChatController(IMediator mediator)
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

        // Отримуємо чати поточного користувача
        var query = new GetChatsByUserIdQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<ChatResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetUserChatQuery(id, userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<ChatResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Чат не знайдено або ви не є його учасником."));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserChatCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var chatId = await _mediator.Send(commandWithUserId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = chatId },
            ApiResponse<object>.SuccessWithData(new { id = chatId }, "Чат успішно створено."));
    }
}
