using Marketplace.Application.Commands.Review;
using Marketplace.Application.Queries.Review;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/reviews")]
[Authorize(Roles = "Admin,Moderator")]
public class AdminReviewController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminReviewController(IMediator mediator)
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
        [FromQuery] double? minRating = null,
        [FromQuery] double? maxRating = null,
        [FromQuery] Guid? productId = null,
        [FromQuery] string? productSlug = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] string? userEmail = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllReviewQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            minRating,
            maxRating,
            productId,
            productSlug,
            userId,
            userEmail);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<ReviewResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetReviewQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<ReviewResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Відгук не знайдено."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] ModeratorUpdateReviewCommand command,
        CancellationToken cancellationToken)
    {
        var commandWithId = command with { Id = id };
        var result = await _mediator.Send(commandWithId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Відгук успішно оновлено."))
            : NotFound(ApiResponse.Failure("Відгук не знайдено або не може бути оновлений."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteReviewCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Відгук не знайдено або не може бути видалений."));
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDelete(
        [FromBody] ModeratorBulkDeleteReviewsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { deletedCount = result },
            $"Успішно видалено {result} відгуків."));
    }

    [HttpGet("average-rating")]
    public async Task<IActionResult> GetAverageRating(
        [FromQuery] Guid? productId = null,
        [FromQuery] string? productSlug = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllReviewQuery(
            ProductId: productId,
            ProductSlug: productSlug,
            PageSize: int.MaxValue); // Отримуємо всі записи для обчислення середнього

        var response = await _mediator.Send(query, cancellationToken);

        if (!response.Data.Any())
        {
            return Ok(ApiResponse<object>.SuccessWithData(
                new { averageRating = 0.0, totalReviews = 0 },
                "Відгуки не знайдені."));
        }

        var averageRating = response.Data.Average(r => r.AverageRating);
        var totalReviews = response.Data.Count();

        return Ok(ApiResponse<object>.SuccessWithData(
            new { averageRating = Math.Round(averageRating, 2), totalReviews },
            "Середній рейтинг успішно обчислено."));
    }
}
