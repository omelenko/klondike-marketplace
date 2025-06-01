using Marketplace.Application.Commands.Meta;
using Marketplace.Application.Commands.Product;
using Marketplace.Application.Commands.ProductImage;
using Marketplace.Application.Queries.Product;
using Marketplace.Application.Queries.ProductImage;
using Marketplace.Application.Requests.Common;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/products")]
[Authorize(Roles = "Admin,Moderator")]
public class AdminProductController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllProductQuery(request.Filter, request.OrderBy, request.Descending, request.Page, request.PageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound(ApiResponse.Failure("Продукт не знайдено."));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreProductCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);

        return response != null
            ? CreatedAtAction(nameof(GetById), new { id = response }, ApiResponse<Guid>.SuccessWithData(response, "Продукт успішно створено."))
            : BadRequest(ApiResponse.Failure("Не вдалося створити продукт."));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var commandWithId = command with { Id = id };
        var result = await _mediator.Send(commandWithId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Продукт успішно оновлено."))
            : NotFound(ApiResponse.Failure("Продукт не знайдено."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Продукт не знайдено."));
    }

    [HttpGet("{id}/images")]
    public async Task<IActionResult> GetImages([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductImagesQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<ProductImageResponse>>.SuccessWithData(response));
    }

    [HttpPost("{id}/images")]
    public async Task<IActionResult> UploadImage([FromRoute] Guid id, IFormFile image, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи продукт існує
        var productQuery = new GetProductQuery(id);
        var product = await _mediator.Send(productQuery, cancellationToken);

        if (product == null)
        {
            return NotFound(ApiResponse.Failure("Продукт не знайдено."));
        }

        // Створюємо команду для завантаження зображення
        var command = new UploadProductImageCommand(id, image);
        var result = await _mediator.Send(command, cancellationToken);

        return result != null
            ? Ok(ApiResponse<Guid>.SuccessWithData(result.Id, "Зображення успішно завантажено."))
            : BadRequest(ApiResponse.Failure("Не вдалося завантажити зображення."));
    }

    [HttpDelete("{productId}/images/{imageId}")]
    public async Task<IActionResult> DeleteImage([FromRoute] Guid productId, [FromRoute] Guid imageId, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи продукт існує
        var productQuery = new GetProductQuery(productId);
        var product = await _mediator.Send(productQuery, cancellationToken);

        if (product == null)
        {
            return NotFound(ApiResponse.Failure("Продукт не знайдено."));
        }

        // Видаляємо зображення
        var command = new DeleteProductImageCommand(productId, imageId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound(ApiResponse.Failure("Зображення не знайдено."));
    }
    [HttpPost("{id}/meta-image")]
    public async Task<IActionResult> UploadMetaImage([FromRoute] Guid id, IFormFile image, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи продукт існує
        var productQuery = new GetProductQuery(id);
        var product = await _mediator.Send(productQuery, cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        // Зчитуємо файл у масив байтів
        using var memoryStream = new MemoryStream();
        await image.CopyToAsync(memoryStream, cancellationToken);
        var imageBytes = memoryStream.ToArray();

        // Створюємо команду для завантаження зображення
        var command = new UploadMetaImageCommand("product", id, image);
        //var command = new UploadProductMetaImageCommand(id, imageBytes, image.FileName, image.ContentType);
        var result = await _mediator.Send(command, cancellationToken);

        return result != null ? Ok(new { success = true }) : BadRequest();
    }

    [HttpDelete("{id}/meta-image")]
    public async Task<IActionResult> DeleteMetaImage([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи продукт існує
        var productQuery = new GetProductQuery(id);
        var product = await _mediator.Send(productQuery, cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        // Видаляємо мета-зображення
        var command = new DeleteMetaImageCommand("product", id);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound();
    }

    // Moderator functionality for product approval/rejection
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingProducts(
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
