using Marketplace.Application.Commands.CartItem;
using Marketplace.Application.Queries.Cart;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserCarts;

[ApiController]
[Route("api/users/me/cart/items")]
[Authorize(Roles = "Buyer, Admin, Moderator")]
public class UserCartItemController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly ICartRepository _cartRepository;

    public UserCartItemController(IMediator mediator, ICartRepository cartRepository)
    {
        _mediator = mediator;
        _cartRepository = cartRepository;
    }

    [HttpPost]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Отримуємо або створюємо кошик користувача
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart == null)
        {
            cart = new Cart(userId);
            await _cartRepository.AddAsync(cart, cancellationToken);
        }

        // Створюємо команду для додавання елемента до кошика
        var command = new StoreCartItemCommand(cart.Id, request.ProductId, request.Quantity);
        var itemId = await _mediator.Send(command, cancellationToken);

        // Отримуємо оновлений кошик
        var updatedCart = await _mediator.Send(new GetCartQuery(userId), cancellationToken);

        return Created(
            $"/api/users/me/cart",
            ApiResponse<object>.SuccessWithData(
                new { itemId, cart = updatedCart },
                "Товар успішно додано до кошика."));
    }

    [HttpPut("{itemId}")]
    public async Task<IActionResult> UpdateItem(
        [FromRoute] Guid itemId,
        [FromBody] UpdateCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Створюємо команду для оновлення елемента кошика
        var command = new UpdateCartItemCommand(itemId, request.Quantity);
        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
        {
            return NotFound(ApiResponse.Failure("Елемент кошика не знайдено."));
        }

        // Отримуємо оновлений кошик
        var updatedCart = await _mediator.Send(new GetCartQuery(userId), cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            updatedCart,
            "Елемент кошика успішно оновлено."));
    }

    [HttpDelete("{itemId}")]
    public async Task<IActionResult> DeleteItem([FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Створюємо команду для видалення елемента кошика
        var command = new DeleteCartItemCommand(itemId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Елемент кошика не знайдено."));
    }
}

// Допоміжні класи для запитів
public class AddCartItemRequest
{
    public Guid ProductId { get; set; }
    public uint Quantity { get; set; } = 1;
}

public class UpdateCartItemRequest
{
    public uint Quantity { get; set; } = 1;
}
