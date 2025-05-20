﻿using Marketplace.Application.Queries.OrderItem;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserOrders;

[ApiController]
[Route("api/users/me/orders/{orderId}/items")]
[Authorize(Roles = "Buyer,Seller,SellerOwner")]
public class UserOrderItemController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserOrderItemController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromRoute] Guid orderId,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId().Value;

        // Отримуємо елементи замовлення
        var query = new GetOrderItemsByOrderIdQuery(
            orderId,
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        if (response == null)
        {
            return NotFound(ApiResponse.Failure("Замовлення не знайдено або воно не належить вам."));
        }

        return Ok(ApiResponse<PaginatedResponse<OrderItemResponse>>.SuccessWithData(response));
    }
}
