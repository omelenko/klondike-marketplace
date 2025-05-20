﻿using Marketplace.Application.Commands.CompanySchedule;
using Marketplace.Application.Queries.CompanySchedule;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/company/schedule")]
[Authorize(Roles = "Seller,SellerOwner")]
public class SellerCompanyScheduleController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerCompanyScheduleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetSchedule(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetSellerCompanyScheduleQuery(userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<List<CompanyScheduleResponse>>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Розклад компанії не знайдено або ви не є продавцем цієї компанії."));
    }

    [HttpPost]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> CreateSchedule([FromBody] CreateSellerCompanyScheduleCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var scheduleId = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { id = scheduleId },
            "Запис розкладу успішно створено."));
    }

    [HttpPut("{scheduleId}")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> UpdateSchedule(
        [FromRoute] Guid scheduleId,
        [FromBody] UpdateSellerCompanyScheduleCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId та ScheduleId для команди
        var commandWithIds = command with { UserId = userId, ScheduleId = scheduleId };
        var result = await _mediator.Send(commandWithIds, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Запис розкладу успішно оновлено."))
            : NotFound(ApiResponse.Failure("Запис розкладу не знайдено або ви не є власником цієї компанії."));
    }

    [HttpDelete("{scheduleId}")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> DeleteSchedule([FromRoute] Guid scheduleId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new DeleteSellerCompanyScheduleCommand(userId, scheduleId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Запис розкладу не знайдено або ви не є власником цієї компанії."));
    }
}
