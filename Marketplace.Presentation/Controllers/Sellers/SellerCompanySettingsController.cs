﻿using Marketplace.Application.Commands.Company;
using Marketplace.Application.Queries.Company;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/company/settings")]
[Authorize(Roles = "SellerOwner")]
public class SellerCompanySettingsController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerCompanySettingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetSellerCompanySettingsQuery(userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<CompanySettingsResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Налаштування компанії не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateSellerCompanySettingsCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var result = await _mediator.Send(commandWithUserId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Налаштування компанії успішно оновлено."))
            : NotFound(ApiResponse.Failure("Налаштування компанії не знайдено або ви не є власником цієї компанії."));
    }
}
