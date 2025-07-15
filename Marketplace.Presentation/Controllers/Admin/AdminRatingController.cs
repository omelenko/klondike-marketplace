using Marketplace.Application.Commands.Rating;
using Marketplace.Application.Queries.Rating;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/ratings")]
[Authorize(Roles = "Admin,Moderator")]
public class AdminRatingController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminRatingController(IMediator mediator)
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
        [FromQuery] int? minService = null,
        [FromQuery] int? maxService = null,
        [FromQuery] int? minDeliveryTime = null,
        [FromQuery] int? maxDeliveryTime = null,
        [FromQuery] int? minAccuracy = null,
        [FromQuery] int? maxAccuracy = null,
        [FromQuery] Guid? productId = null,
        [FromQuery] string? productSlug = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] string? userEmail = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllRatingQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            minRating,
            maxRating,
            minService,
            maxService,
            minDeliveryTime,
            maxDeliveryTime,
            minAccuracy,
            maxAccuracy,
            productId,
            productSlug,
            userId,
            userEmail);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<RatingResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetRatingQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<RatingResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Рейтинг не знайдено."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] ModeratorUpdateRatingCommand command,
        CancellationToken cancellationToken)
    {
        var commandWithId = command with { Id = id };
        var result = await _mediator.Send(commandWithId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Рейтинг успішно оновлено."))
            : NotFound(ApiResponse.Failure("Рейтинг не знайдено або не може бути оновлений."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteRatingCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Рейтинг не знайдено або не може бути видалений."));
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDelete(
        [FromBody] ModeratorBulkDeleteRatingsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { deletedCount = result },
            $"Успішно видалено {result} рейтингів."));
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics(
        [FromQuery] Guid? productId = null,
        [FromQuery] string? productSlug = null,
        [FromQuery] Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllRatingQuery(
            ProductId: productId,
            ProductSlug: productSlug,
            UserId: userId,
            PageSize: int.MaxValue); // Отримуємо всі записи для статистики

        var response = await _mediator.Send(query, cancellationToken);

        if (!response.Data.Any())
        {
            return Ok(ApiResponse<object>.SuccessWithData(
                new {
                    totalRatings = 0,
                    averageRating = 0.0,
                    averageService = 0.0,
                    averageDeliveryTime = 0.0,
                    averageAccuracy = 0.0,
                    ratingDistribution = new Dictionary<int, int>()
                },
                "Рейтинги не знайдені."));
        }

        var ratings = response.Data;
        var totalRatings = ratings.Count();
        var averageRating = ratings.Average(r => r.AverageRating);
        var averageService = ratings.Average(r => r.Service);
        var averageDeliveryTime = ratings.Average(r => r.DeliveryTime);
        var averageAccuracy = ratings.Average(r => r.Accuracy);

        // Розподіл рейтингів по зірочках (1-5)
        var ratingDistribution = new Dictionary<int, int>();
        for (int i = 1; i <= 5; i++)
        {
            ratingDistribution[i] = ratings.Count(r => Math.Round(r.AverageRating) == i);
        }

        return Ok(ApiResponse<object>.SuccessWithData(
            new {
                totalRatings,
                averageRating = Math.Round(averageRating, 2),
                averageService = Math.Round(averageService, 2),
                averageDeliveryTime = Math.Round(averageDeliveryTime, 2),
                averageAccuracy = Math.Round(averageAccuracy, 2),
                ratingDistribution
            },
            "Статистика рейтингів успішно обчислена."));
    }
}
