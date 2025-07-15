using Marketplace.Application.Commands.CartItem;
using Marketplace.Application.Queries.Cart;
using Marketplace.Application.Queries.User;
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
        Console.WriteLine($"AddItem - UserId: {userId}");

        // Перевіряємо, чи існує користувач
        var userExists = await _mediator.Send(new GetUserByIdQuery(userId), cancellationToken);
        if (userExists == null)
        {
            Console.WriteLine($"AddItem - User with ID {userId} not found in database");
            return BadRequest(ApiResponse.Failure("Користувач не знайдений"));
        }

        // Отримуємо або створюємо кошик користувача
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart == null)
        {
            Console.WriteLine($"AddItem - Creating new cart for user {userId}");
            cart = new Cart(userId);
            await _cartRepository.AddAsync(cart, cancellationToken);
        }

        // Створюємо команду для додавання елемента до кошика
        var command = new StoreCartItemCommand(cart.Id, request.ProductId, request.Quantity, request.Attributes);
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
        var command = new UpdateCartItemCommand(itemId, request.Quantity, request.Attributes);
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

    /// <summary>
    /// Атрибути товару (колір, розмір, тощо)
    /// Приклад: {"color": "red", "size": "L"}
    /// </summary>
    public Dictionary<string, string> Attributes { get; set; }
}

public class UpdateCartItemRequest
{
    public uint Quantity { get; set; } = 1;

    /// <summary>
    /// Атрибути товару (колір, розмір, тощо)
    /// </summary>
    public Dictionary<string, string> Attributes { get; set; }
}
