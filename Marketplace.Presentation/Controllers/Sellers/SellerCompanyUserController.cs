﻿using Marketplace.Application.Commands.CompanyUser;
using Marketplace.Application.Queries.CompanyUser;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/company/users")]
[Authorize(Roles = "SellerOwner")]
public class SellerCompanyUserController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerCompanyUserController(IMediator mediator)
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

        var query = new GetSellerCompanyUsersQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<PaginatedResponse<CompanyUserResponse>>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPost]
    public async Task<IActionResult> AddUser([FromBody] AddSellerCompanyUserCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо OwnerUserId для команди
        var commandWithUserId = command with { OwnerUserId = userId };
        var companyUserId = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { id = companyUserId },
            "Користувача успішно додано до компанії."));
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> UpdateUser(
        [FromRoute] Guid userId,
        [FromBody] UpdateSellerCompanyUserCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId().Value;

        // Встановлюємо OwnerUserId та UserIdToUpdate для команди
        var commandWithIds = command with { OwnerUserId = currentUserId, UserIdToUpdate = userId };
        var result = await _mediator.Send(commandWithIds, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Статус користувача успішно оновлено."))
            : NotFound(ApiResponse.Failure("Користувача не знайдено в компанії або ви не є власником цієї компанії."));
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId().Value;

        // Перевіряємо, чи користувач не намагається видалити сам себе
        if (currentUserId == userId)
        {
            return BadRequest(ApiResponse.Failure("Ви не можете видалити себе з компанії."));
        }

        var command = new DeleteSellerCompanyUserCommand(currentUserId, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Користувача не знайдено в компанії або ви не є власником цієї компанії."));
    }
}
