﻿using Marketplace.Application.Queries.Admin;
using Marketplace.Application.Responses.Admin;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin,Moderator")]
[Route("api/admin/dashboard")]
public class AdminDashboardController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminDashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardData(CancellationToken cancellationToken = default)
    {
        var query = new GetAdminDashboardDataQuery();
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<AdminDashboardResponse>.SuccessWithData(response));
    }

    [HttpGet("sales")]
    public async Task<IActionResult> GetSalesData(
        [FromQuery] string period = "month",
        CancellationToken cancellationToken = default)
    {
        var query = new GetAdminSalesDataQuery(period);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<AdminSalesDataItem>>.SuccessWithData(response));
    }

    [HttpGet("orders-by-status")]
    public async Task<IActionResult> GetOrdersByStatus(CancellationToken cancellationToken = default)
    {
        var query = new GetAdminOrdersByStatusQuery();
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<AdminOrdersByStatusItem>>.SuccessWithData(response));
    }

    [HttpGet("recent-orders")]
    public async Task<IActionResult> GetRecentOrders(
        [FromQuery] int limit = 5,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAdminRecentOrdersQuery(limit);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<AdminRecentOrderResponse>>.SuccessWithData(response));
    }

    [HttpGet("pending-seller-requests")]
    public async Task<IActionResult> GetPendingSellerRequests(
        [FromQuery] int limit = 5,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAdminPendingSellerRequestsQuery(limit);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<AdminSellerRequestResponse>>.SuccessWithData(response));
    }

    [HttpGet("site-profit")]
    public async Task<IActionResult> GetSiteProfitData(
        [FromQuery] string period = "month",
        CancellationToken cancellationToken = default)
    {
        // Get sales data for the specified period
        var query = new GetAdminSalesDataQuery(period);
        var salesData = await _mediator.Send(query, cancellationToken);

        // Calculate site profit (15% commission from sales)
        var siteProfitData = salesData.Select(item => new AdminSalesDataItem
        {
            Label = item.Label,
            Value = item.Value * 0.15m, // 15% commission
            Date = item.Date
        }).ToList();

        return Ok(ApiResponse<List<AdminSalesDataItem>>.SuccessWithData(siteProfitData));
    }
}
