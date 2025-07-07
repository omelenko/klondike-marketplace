using Marketplace.Application.Commands.WishlistItem;
using Marketplace.Application.Queries.Wishlist;
using Marketplace.Application.Queries.WishlistItem;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserWishlists;

[ApiController]
[Route("api/users/me/wishlist/items")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserWishlistItemController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly IWishlistRepository _wishlistRepository;
    public UserWishlistItemController(IMediator mediator, IWishlistRepository wishlistRepository)
    {
        _wishlistRepository = wishlistRepository;
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetItems(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId()!.Value;

        // Отримуємо wishlist користувача
        var wishlist = await _wishlistRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wishlist == null)
        {
            // Повертаємо порожній список, якщо wishlist не існує
            return Ok(ApiResponse<object>.SuccessWithData(new { items = new List<object>(), total = 0 }));
        }

        // Отримуємо елементи wishlist
        var query = new GetAllWishlistItemQuery(
            WishlistId: wishlist.Id,
            Filter: filter,
            OrderBy: orderBy,
            Descending: descending,
            Page: page,
            PageSize: pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(response));
    }

    [HttpPost]
    public async Task<IActionResult> AddItem([FromBody] AddWishlistItemRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Отримуємо або створюємо кошик користувача
        var wishlist = await _wishlistRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wishlist == null)
        {
            wishlist = new Wishlist(userId);
            await _wishlistRepository.AddAsync(wishlist, cancellationToken);
        }

        var command1 = new GetAllWishlistItemQuery(WishlistId: wishlist.Id);
        var existingItems = await _mediator.Send(command1, cancellationToken);
        // Перевіряємо, чи товар вже є в кошику
        if (existingItems.Data.Any(item => item.ProductId == request.ProductId))
        {
            return BadRequest(ApiResponse.Failure("Товар вже є в кошику."));
        }
        // Створюємо команду для додавання елемента до кошика
        var command = new StoreWishlistItemCommand(wishlist.Id, request.ProductId);
        var itemId = await _mediator.Send(command, cancellationToken);

        // Отримуємо оновлений кошик
        var updatedWishlist = await _mediator.Send(new GetWishlistQuery(userId), cancellationToken);

        return Created(
            $"/api/users/me/wishlist",
            ApiResponse<object>.SuccessWithData(
                new { itemId, wishlist = updatedWishlist },
                "Товар успішно додано до кошика."));
    }

    [HttpGet("{itemId}")]
    public async Task<IActionResult> GetItem([FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Отримуємо елемент wishlist
        var query = new GetWishlistItemQuery(itemId);
        var item = await _mediator.Send(query, cancellationToken);

        if (item == null)
        {
            return NotFound(ApiResponse.Failure("Елемент списку бажань не знайдено."));
        }

        // Перевіряємо, чи елемент належить поточному користувачу
        var wishlist = await _wishlistRepository.GetByIdAsync(item.WishlistId, cancellationToken);
        if (wishlist == null || wishlist.UserId != userId)
        {
            return Forbid();
        }

        return Ok(ApiResponse<WishlistItemResponse>.SuccessWithData(item));
    }

    [HttpDelete("{itemId}")]
    public async Task<IActionResult> DeleteItem([FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Спочатку перевіряємо, чи елемент існує та належить користувачу
        var query = new GetWishlistItemQuery(itemId);
        var item = await _mediator.Send(query, cancellationToken);

        if (item == null)
        {
            return NotFound(ApiResponse.Failure("Елемент списку бажань не знайдено."));
        }

        // Перевіряємо, чи елемент належить поточному користувачу
        var wishlist = await _wishlistRepository.GetByIdAsync(item.WishlistId, cancellationToken);
        if (wishlist == null || wishlist.UserId != userId)
        {
            return Forbid();
        }

        // Створюємо команду для видалення елемента
        var command = new DeleteWishlistItemCommand(itemId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Елемент списку бажань не знайдено."));
    }
}
public class AddWishlistItemRequest
{
    public Guid ProductId { get; set; }
}