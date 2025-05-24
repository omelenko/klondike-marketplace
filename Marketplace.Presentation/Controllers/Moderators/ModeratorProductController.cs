using Marketplace.Application.Commands.Product;
using Marketplace.Application.Queries.Product;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Moderators;

[ApiController]
[Route("api/moderators/products")]
[Authorize(Roles = "Admin, Moderator")]
public class ModeratorProductController : BasicApiController
{
    private readonly IMediator _mediator;

    public ModeratorProductController(IMediator mediator)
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
        var query = new GetPendingProductsQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<ProductResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<ProductResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Продукт не знайдено."));
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveProduct([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var command = new ModeratorApproveProductCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Продукт успішно схвалено."))
            : NotFound(ApiResponse.Failure("Продукт не знайдено або не може бути схвалений."));
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectProduct(
        [FromRoute] Guid id,
        [FromBody] ModeratorRejectProductCommand command,
        CancellationToken cancellationToken)
    {
        var commandWithId = command with { ProductId = id };
        var result = await _mediator.Send(commandWithId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Продукт успішно відхилено."))
            : NotFound(ApiResponse.Failure("Продукт не знайдено або не може бути відхилений."));
    }

    [HttpPost("bulk-approve")]
    public async Task<IActionResult> BulkApproveProducts(
        [FromBody] ModeratorBulkApproveProductsCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var commandWithModeratorId = command with { ModeratorId = userId };
        var result = await _mediator.Send(commandWithModeratorId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { approvedCount = result },
            $"Успішно схвалено {result} продуктів."));
    }

    [HttpPost("bulk-reject")]
    public async Task<IActionResult> BulkRejectProducts(
        [FromBody] ModeratorBulkRejectProductsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { rejectedCount = result },
            $"Успішно відхилено {result} продуктів."));
    }
}
