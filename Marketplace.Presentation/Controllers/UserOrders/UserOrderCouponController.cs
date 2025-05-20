﻿using Marketplace.Application.Queries.OrderCoupon;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserOrders;

[ApiController]
[Route("api/users/me/orders/{orderId}/coupons")]
[Authorize(Roles = "Buyer,Seller,SellerOwner")]
public class UserOrderCouponController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserOrderCouponController(IMediator mediator)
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

        // Отримуємо купони замовлення
        var query = new GetOrderCouponsByOrderIdQuery(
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

        return Ok(ApiResponse<PaginatedResponse<OrderCouponResponse>>.SuccessWithData(response));
    }
}
