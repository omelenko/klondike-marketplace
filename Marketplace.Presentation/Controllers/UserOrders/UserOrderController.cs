using Marketplace.Application.Commands.Order;
using Marketplace.Application.Queries.Order;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserOrders;

[ApiController]
[Route("api/users/me/orders")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserOrderController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserOrderController(IMediator mediator)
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

        // Отримуємо замовлення поточного користувача
        var query = new GetOrdersByUserIdQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<OrderResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetUserOrderQuery(id, userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<OrderResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Замовлення не знайдено."));
    }

    [HttpPost]
    [Authorize(Roles = "Buyer")]
    public async Task<IActionResult> Create([FromBody] StoreOrderCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо CustomerId для команди
        var commandWithUserId = command with { CustomerId = userId };
        var response = await _mediator.Send(commandWithUserId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response },
            ApiResponse<object>.SuccessWithData(new { id = response }, "Замовлення успішно створено."));
    }

    [HttpPut("{id}/cancel")]
    [Authorize(Roles = "Buyer")]
    public async Task<IActionResult> Cancel([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new CancelOrderCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Замовлення успішно скасовано."))
            : BadRequest(ApiResponse.Failure("Не вдалося скасувати замовлення. Можливо, воно вже оброблено або не належить вам."));
    }
}
