﻿using Marketplace.Application.Queries.Order;
using Marketplace.Application.Queries.OrderItem;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/orders")]
[Authorize(Roles = "Seller,SellerOwner")]
public class SellerOrderController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerOrderController(IMediator mediator)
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

        var query = new GetSellerOrdersQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<PaginatedResponse<OrderResponse>>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Замовлення не знайдено або ви не маєте доступу до них."));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetSellerOrderQuery(id, userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<OrderResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Замовлення не знайдено або ви не маєте доступу до нього."));
    }

    [HttpGet("{id}/items")]
    public async Task<IActionResult> GetItems(
        [FromRoute] Guid id,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetSellerOrderItemsQuery(
            id,
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<PaginatedResponse<OrderItemResponse>>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Замовлення не знайдено або ви не маєте доступу до нього."));
    }
}
