﻿using Marketplace.Application.Commands.SellerRequest;
using Marketplace.Application.Queries.SellerRequest;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserSellerRequests;

[ApiController]
[Route("api/users/me/seller-requests")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserSellerRequestController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserSellerRequestController(IMediator mediator)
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

        // Отримуємо запити на роль продавця поточного користувача
        var query = new GetSellerRequestsByUserIdQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<SellerRequestResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetUserSellerRequestQuery(id, userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<SellerRequestResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Запит на роль продавця не знайдено або він не належить вам."));
    }

    [HttpPost]
    [Authorize(Roles = "Buyer,Moderator,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateUserSellerRequestCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var requestId = await _mediator.Send(commandWithUserId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = requestId },
            ApiResponse<object>.SuccessWithData(new { id = requestId }, "Запит на роль продавця успішно створено."));
    }

    /// <summary>
    /// Завантажити зображення для заявки продавця
    /// </summary>
    /// <param name="id">ID заявки</param>
    /// <param name="imageType">Тип зображення (logo або meta)</param>
    /// <param name="file">Файл зображення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>URL завантаженого зображення</returns>
    [HttpPost("{id}/images/{imageType}")]
    [Authorize(Roles = "Buyer,Moderator,Admin")]
    public async Task<IActionResult> UploadImage(
        [FromRoute] Guid id,
        [FromRoute] string imageType,
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse.Failure("Не вибрано файл для завантаження."));

        if (!new[] { "logo", "meta" }.Contains(imageType.ToLower()))
            return BadRequest(ApiResponse.Failure("Невідомий тип зображення. Дозволені: logo, meta"));

        var userId = GetCurrentUserId().Value;

        // Перевіряємо, чи заявка належить поточному користувачу
        var sellerRequest = await _mediator.Send(new GetUserSellerRequestQuery(id, userId), cancellationToken);
        if (sellerRequest == null)
            return NotFound(ApiResponse.Failure("Заявку не знайдено або ви не маєте до неї доступу."));

        try
        {
            var command = new UploadSellerRequestImageCommand(id, file, imageType);
            var imageUrl = await _mediator.Send(command, cancellationToken);

            return Ok(ApiResponse<object>.SuccessWithData(
                new { imageUrl },
                $"Зображення {imageType} успішно завантажено."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Помилка завантаження зображення: {ex.Message}"));
        }
    }
}
