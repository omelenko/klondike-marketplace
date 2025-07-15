﻿using Marketplace.Application.Commands.Coupon;
using Marketplace.Application.Queries.Coupon;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserCoupons;

[ApiController]
[Route("api/users/me/coupons")]
[Authorize(Roles = "Buyer, Admin, Moderator")]
public class UserCouponController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly MarketplaceDbContext _context;

    public UserCouponController(IMediator mediator, MarketplaceDbContext context)
    {
        _mediator = mediator;
        _context = context;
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

    [HttpPost("create-test-coupons")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTestCoupons(CancellationToken cancellationToken)
    {
        try
        {
            // Видаляємо існуючі тестові купони
            var existingTestCoupons = _context.Coupons
                .Where(c => c.Code.StartsWith("TEST") || c.Code == "WELCOME20")
                .ToList();

            if (existingTestCoupons.Any())
            {
                _context.Coupons.RemoveRange(existingTestCoupons);
            }

            // Створюємо нові тестові купони
            var testCoupons = new List<Coupon>
            {
                new Coupon("TEST10", 10, DiscountType.Percentage, 100, DateTime.UtcNow.AddDays(30)),
                new Coupon("TEST50", 50, DiscountType.Fixed, 50, DateTime.UtcNow.AddDays(60)),
                new Coupon("WELCOME20", 20, DiscountType.Percentage, null, null)
            };

            _context.Coupons.AddRange(testCoupons);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(ApiResponse.SuccessResponse($"Створено {testCoupons.Count} тестових купонів: {string.Join(", ", testCoupons.Select(c => c.Code))}"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Помилка при створенні тестових купонів: {ex.Message}"));
        }
    }



    [HttpPost("create-shipping-methods")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateShippingMethods(CancellationToken cancellationToken)
    {
        try
        {
            // Видаляємо існуючі методи доставки
            var existingMethods = _context.ShippingMethods.ToList();
            if (existingMethods.Any())
            {
                _context.ShippingMethods.RemoveRange(existingMethods);
            }

            // Створюємо нові методи доставки
            var shippingMethods = new List<ShippingMethod>
            {
                new ShippingMethod(
                    priceAmount: 50m,
                    priceCurrency: Currency.UAH,
                    estimatedDays: 2,
                    name: Name.NovaPoshta
                ),
                new ShippingMethod(
                    priceAmount: 40m,
                    priceCurrency: Currency.UAH,
                    estimatedDays: 5,
                    name: Name.UkrPoshta
                ),
                new ShippingMethod(
                    priceAmount: 100m,
                    priceCurrency: Currency.UAH,
                    estimatedDays: 1,
                    name: Name.Courier
                ),
                new ShippingMethod(
                    priceAmount: 0m,
                    priceCurrency: Currency.UAH,
                    estimatedDays: 0,
                    name: Name.SelfPickup
                )
            };

            _context.ShippingMethods.AddRange(shippingMethods);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(ApiResponse.SuccessResponse($"Створено {shippingMethods.Count} методів доставки: {string.Join(", ", shippingMethods.Select(s => s.Name.ToString()))}"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Помилка при створенні методів доставки: {ex.Message}"));
        }
    }
}
