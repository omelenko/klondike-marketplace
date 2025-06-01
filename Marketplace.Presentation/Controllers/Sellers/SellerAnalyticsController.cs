using Marketplace.Application.Queries.Analytics;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/analytics")]
[Authorize(Roles = "Seller,SellerOwner")]
public class SellerAnalyticsController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerAnalyticsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetProductAnalytics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId()!.Value;

        var query = new GetSellerProductAnalyticsQuery(userId, startDate, endDate);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<ProductAnalyticsResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Аналітика продуктів не знайдена або ви не маєте доступу до неї."));
    }

    [HttpGet("orders")]
    public async Task<IActionResult> GetOrderAnalytics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId()!.Value;

        var query = new GetSellerOrderAnalyticsQuery(userId, startDate, endDate);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<OrderAnalyticsResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Аналітика замовлень не знайдена або ви не маєте доступу до неї."));
    }

    [HttpGet("company")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> GetCompanyAnalytics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId()!.Value;

        var query = new GetSellerCompanyAnalyticsQuery(userId, startDate, endDate);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<CompanyAnalyticsResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Аналітика компанії не знайдена або ви не маєте доступу до неї."));
    }
}
