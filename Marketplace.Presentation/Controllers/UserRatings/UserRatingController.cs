using Marketplace.Application.Commands.Rating;
using Marketplace.Application.Queries.Rating;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserRatings;

[ApiController]
[Route("api/users/me/ratings")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserRatingController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserRatingController(IMediator mediator)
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

        // Отримуємо рейтинги поточного користувача
        var query = new GetUserRatingsQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<RatingResponse>>.SuccessWithData(response));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRatingCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var ratingId = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { id = ratingId },
            "Рейтинг успішно створено."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateUserRatingCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо RatingId та UserId для команди
        var commandWithIds = command with { RatingId = id, UserId = userId };
        var result = await _mediator.Send(commandWithIds, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Рейтинг успішно оновлено."))
            : NotFound(ApiResponse.Failure("Рейтинг не знайдено або він не належить вам."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new DeleteUserRatingCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Рейтинг не знайдено або він не належить вам."));
    }
}
