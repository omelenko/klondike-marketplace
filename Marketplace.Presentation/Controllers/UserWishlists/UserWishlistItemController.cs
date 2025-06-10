using Marketplace.Application.Commands.WishlistItem;
using Marketplace.Application.Queries.Wishlist;
using Marketplace.Application.Queries.WishlistItem;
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

    [HttpDelete("{itemId}")]
    public async Task<IActionResult> DeleteItem([FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Створюємо команду для видалення елемента кошика
        var command = new DeleteWishlistItemCommand(itemId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Елемент кошика не знайдено."));
    }
}
public class AddWishlistItemRequest
{
    public Guid ProductId { get; set; }
}