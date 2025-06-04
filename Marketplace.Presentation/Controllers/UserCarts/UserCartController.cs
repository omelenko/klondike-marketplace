using Marketplace.Application.Commands.Cart;
using Marketplace.Application.Queries.Cart;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserCarts;

[ApiController]
[Route("api/users/me/cart")]
[Authorize(Roles = "Buyer, Admin, Moderator")]
public class UserCartController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserCartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetCartQuery(userId);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<CartResponse>.SuccessWithData(response));
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new ClearCartCommand(userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Кошик не знайдено."));
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutCartCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };

        var orderId = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { orderId },
            "Замовлення успішно створено."));
    }
}
