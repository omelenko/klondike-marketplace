using Marketplace.Application.Commands.Review;
using Marketplace.Application.Queries.Review;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserReviews;

[ApiController]
[Route("api/users/me/reviews")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserReviewController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserReviewController(IMediator mediator)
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

        // Отримуємо відгуки поточного користувача
        var query = new GetUserReviewsQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<ReviewResponse>>.SuccessWithData(response));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserReviewCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var reviewId = await _mediator.Send(commandWithUserId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { id = reviewId },
            "Відгук успішно створено."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateUserReviewCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо ReviewId та UserId для команди
        var commandWithIds = command with { ReviewId = id, UserId = userId };
        var result = await _mediator.Send(commandWithIds, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Відгук успішно оновлено."))
            : NotFound(ApiResponse.Failure("Відгук не знайдено або він не належить вам."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new DeleteUserReviewCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Відгук не знайдено або він не належить вам."));
    }
}
