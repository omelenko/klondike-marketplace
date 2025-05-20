﻿using Marketplace.Application.Commands.WishlistItem;
using Marketplace.Application.Queries.Wishlist;
using Marketplace.Application.Queries.WishlistItem;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserWishlists;

[ApiController]
[Route("api/users/me/wishlists/{wishlistId}/items")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserWishlistItemController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserWishlistItemController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromRoute] Guid wishlistId,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        // Перевіряємо, чи список бажань належить поточному користувачу
        var wishlist = await _mediator.Send(new GetWishlistQuery(wishlistId), cancellationToken);
        if (wishlist == null)
        {
            return NotFound(ApiResponse.Failure("Список бажань не знайдено."));
        }

        if (wishlist.UserId != userId.Value)
        {
            return Forbid();
        }

        // Отримуємо елементи списку бажань
        var query = new GetAllWishlistItemQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            wishlistId);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<WishlistItemResponse>>.SuccessWithData(response));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromRoute] Guid wishlistId,
        [FromBody] StoreWishlistItemCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Перевіряємо, чи список бажань належить поточному користувачу
        var wishlist = await _mediator.Send(new GetWishlistQuery(wishlistId), cancellationToken);
        if (wishlist == null)
        {
            return NotFound(ApiResponse.Failure("Список бажань не знайдено."));
        }

        if (wishlist.UserId != userId.Value)
        {
            return Forbid();
        }

        // Встановлюємо WishlistId для команди
        var commandWithWishlistId = command with { WishlistId = wishlistId };
        var response = await _mediator.Send(commandWithWishlistId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { wishlistId, itemId = response },
            ApiResponse<object>.SuccessWithData(new { id = response }, "Елемент успішно додано до списку бажань."));
    }

    [HttpGet("{itemId}")]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid wishlistId,
        [FromRoute] Guid itemId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Перевіряємо, чи список бажань належить поточному користувачу
        var wishlist = await _mediator.Send(new GetWishlistQuery(wishlistId), cancellationToken);
        if (wishlist == null)
        {
            return NotFound(ApiResponse.Failure("Список бажань не знайдено."));
        }

        if (wishlist.UserId != userId.Value)
        {
            return Forbid();
        }

        // Отримуємо елемент списку бажань
        var query = new GetWishlistItemQuery(itemId);
        var response = await _mediator.Send(query, cancellationToken);

        // Перевіряємо, чи елемент належить до вказаного списку бажань
        if (response != null && response.WishlistId != wishlistId)
        {
            return NotFound(ApiResponse.Failure("Елемент не належить до вказаного списку бажань."));
        }

        return response != null
            ? Ok(ApiResponse<WishlistItemResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Елемент списку бажань не знайдено."));
    }

    [HttpDelete("{itemId}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid wishlistId,
        [FromRoute] Guid itemId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Перевіряємо, чи список бажань належить поточному користувачу
        var wishlist = await _mediator.Send(new GetWishlistQuery(wishlistId), cancellationToken);
        if (wishlist == null)
        {
            return NotFound(ApiResponse.Failure("Список бажань не знайдено."));
        }

        if (wishlist.UserId != userId.Value)
        {
            return Forbid();
        }

        // Отримуємо елемент списку бажань
        var item = await _mediator.Send(new GetWishlistItemQuery(itemId), cancellationToken);
        if (item == null)
        {
            return NotFound(ApiResponse.Failure("Елемент списку бажань не знайдено."));
        }

        // Перевіряємо, чи елемент належить до вказаного списку бажань
        if (item.WishlistId != wishlistId)
        {
            return NotFound(ApiResponse.Failure("Елемент не належить до вказаного списку бажань."));
        }

        // Видаляємо елемент списку бажань
        var command = new DeleteWishlistItemCommand(itemId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Елемент списку бажань не знайдено."));
    }
}
