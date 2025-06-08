using Marketplace.Application.Commands.Wishlist;
using Marketplace.Application.Queries.Wishlist;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserWishlists;

[ApiController]
[Route("api/users/me/wishlist")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserWishlistController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserWishlistController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[HttpGet]
    //public async Task<IActionResult> GetAll(
    //    [FromQuery] string? filter = null,
    //    [FromQuery] string? orderBy = null,
    //    [FromQuery] bool descending = false,
    //    [FromQuery] int? page = null,
    //    [FromQuery] int? pageSize = null,
    //    CancellationToken cancellationToken = default)
    //{
    //    var userId = GetCurrentUserId();

    //    // Отримуємо списки бажань поточного користувача
    //    var query = new GetAllWishlistQuery(
    //        filter,
    //        orderBy,
    //        descending,
    //        page,
    //        pageSize,
    //        userId.Value);
    //    var response = await _mediator.Send(query, cancellationToken);

    //    return Ok(ApiResponse<PaginatedResponse<WishlistResponse>>.SuccessWithData(response));
    //}

    [HttpGet]
    public async Task<IActionResult> GetWishlist(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var query = new GetWishlistQuery(userId);
        var response = await _mediator.Send(query, cancellationToken);

        // Перевіряємо, чи список бажань належить поточному користувачу
        if (response != null && response.UserId != userId)
        {
            return Forbid();
        }

        return response != null
            ? Ok(ApiResponse<WishlistResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Список бажань не знайдено."));
    }

    //[HttpPost]
    //public async Task<IActionResult> Create([FromBody] StoreWishlistCommand command, CancellationToken cancellationToken)
    //{
    //    var userId = GetCurrentUserId();

    //    // Встановлюємо UserId для команди
    //    var commandWithUserId = command with { UserId = userId.Value };
    //    var response = await _mediator.Send(commandWithUserId, cancellationToken);

    //    return CreatedAtAction(
    //        nameof(GetById),
    //        new { id = response },
    //        ApiResponse<object>.SuccessWithData(new { id = response }, "Список бажань успішно створено."));
    //}

    //[HttpPut("{id}")]
    //public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateWishlistCommand command, CancellationToken cancellationToken)
    //{
    //    var userId = GetCurrentUserId();

    //    // Перевіряємо, чи список бажань належить поточному користувачу
    //    var wishlist = await _mediator.Send(new GetWishlistQuery(id), cancellationToken);
    //    if (wishlist != null && wishlist.UserId != userId.Value)
    //    {
    //        return Forbid();
    //    }

    //    // Переконуємося, що ID з маршруту використовується для команди
    //    var commandWithId = command with { Id = id };
    //    await _mediator.Send(commandWithId, cancellationToken);

    //    return Ok(ApiResponse.SuccessResponse("Список бажань успішно оновлено."));
    //}

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Перевіряємо, чи список бажань належить поточному користувачу
        var wishlist = await _mediator.Send(new GetWishlistQuery(id), cancellationToken);
        if (wishlist != null && wishlist.UserId != userId.Value)
        {
            return Forbid();
        }

        // Видаляємо список бажань
        var command = new DeleteWishlistCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Список бажань не знайдено."));
    }
}
