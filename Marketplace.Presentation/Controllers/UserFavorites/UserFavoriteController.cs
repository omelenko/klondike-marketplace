﻿using Marketplace.Application.Commands.Favorite;
using Marketplace.Application.Queries.Favorite;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserFavorites;

[ApiController]
[Route("api/users/me/favorites")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserFavoriteController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserFavoriteController(IMediator mediator)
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

        // Отримуємо улюблені товари поточного користувача
        var query = new GetAllFavoriteQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            userId);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<FavoriteResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetFavoriteQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        // Перевіряємо, чи улюблений товар належить поточному користувачу
        if (response != null && response.UserId != userId)
        {
            return Forbid();
        }

        return response != null
            ? Ok(ApiResponse<FavoriteResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Улюблений товар не знайдено."));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreFavoriteCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var response = await _mediator.Send(commandWithUserId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response },
            ApiResponse<object>.SuccessWithData(new { id = response }, "Товар успішно додано до улюблених."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateFavoriteCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Переконуємося, що ID з маршруту використовується для команди
        var commandWithId = command with { Id = id };

        // Встановлюємо UserId для команди, щоб обмежити доступ тільки до улюблених товарів поточного користувача
        var commandWithUserId = commandWithId with { UserId = userId };
        await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("Улюблений товар успішно оновлено."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Перевіряємо, чи улюблений товар належить поточному користувачу
        var favorite = await _mediator.Send(new GetFavoriteQuery(id), cancellationToken);
        if (favorite != null && favorite.UserId != userId)
        {
            return Forbid();
        }

        // Видаляємо улюблений товар
        var command = new DeleteFavoriteCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Улюблений товар не знайдено."));
    }
}
