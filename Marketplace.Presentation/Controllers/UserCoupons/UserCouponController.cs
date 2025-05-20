﻿using Marketplace.Application.Commands.Coupon;
using Marketplace.Application.Queries.Coupon;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserCoupons;

[ApiController]
[Route("api/users/me/coupons")]
[Authorize(Roles = "Buyer")]
public class UserCouponController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserCouponController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("apply")]
    public async Task<IActionResult> Apply([FromBody] ApplyCouponCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var result = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("Купон успішно застосовано до замовлення."));
    }

    [HttpGet("validate")]
    public async Task<IActionResult> Validate([FromQuery] string code, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new ValidateCouponQuery(code);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<CouponValidationResponse>.SuccessWithData(response));
    }
}
