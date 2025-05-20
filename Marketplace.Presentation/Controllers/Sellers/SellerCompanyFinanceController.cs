﻿using Marketplace.Application.Commands.CompanyFinance;
using Marketplace.Application.Queries.CompanyFinance;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/company/finance")]
[Authorize(Roles = "SellerOwner")]
public class SellerCompanyFinanceController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerCompanyFinanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetFinance(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetSellerCompanyFinanceQuery(userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<CompanyFinanceResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Фінансові налаштування компанії не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateFinance([FromBody] UpdateSellerCompanyFinanceCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var result = await _mediator.Send(commandWithUserId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Фінансові налаштування компанії успішно оновлено."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є власником цієї компанії."));
    }
}
