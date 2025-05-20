﻿using Marketplace.Application.Commands.Address;
using Marketplace.Application.Queries.Address;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Addresses;

[ApiController]
[Route("api/users/me/addresses")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserAddressController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserAddressController(IMediator mediator)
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

        // Отримуємо адреси поточного користувача
        var query = new GetAllAddressQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            userId);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<AddressResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetAddressQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        // Перевіряємо, чи адреса належить поточному користувачу
        if (response != null && response.UserId.HasValue && response.UserId.Value != userId)
        {
            return Forbid();
        }

        return response != null
            ? Ok(ApiResponse<AddressResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Адресу не знайдено."));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreAddressCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId.Value };
        var response = await _mediator.Send(commandWithUserId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response },
            ApiResponse<object>.SuccessWithData(new { id = response }, "Адресу успішно створено."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAddressCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Переконуємося, що ID з маршруту використовується для команди
        var commandWithId = command with { Id = id };

        // Встановлюємо UserId для команди, щоб обмежити доступ тільки до адрес поточного користувача
        var commandWithUserId = commandWithId with { UserId = userId.Value };
        var response = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse<AddressResponse>.SuccessWithData(response, "Адресу успішно оновлено."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Передаємо UserId для команди, щоб обмежити доступ тільки до адрес поточного користувача
        var command = new DeleteAddressCommand(id, userId.Value);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Адресу не знайдено."));
    }
}
