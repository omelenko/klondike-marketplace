using Marketplace.Application.Queries.Product;
using Marketplace.Application.Queries.ProductImage;
using Marketplace.Application.Requests.Common;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Products;

[ApiController]
[Route("api/products")]
public class ProductController : BasicApiController
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequest request,
        [FromQuery] string? status = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? stock = null,
        CancellationToken cancellationToken = default)
    {
        // Parse status if provided
        Domain.Entities.ProductStatus? productStatus = null;
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<Domain.Entities.ProductStatus>(status, true, out var parsedStatus))
        {
            productStatus = parsedStatus;
        }

        var query = new GetAllProductQuery(
            request.Filter,
            request.OrderBy,
            request.Descending,
            request.Page,
            request.PageSize,
            productStatus,
            categoryId,
            stock);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var query = new GetProductBySlugQuery(slug);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("{id}/images")]
    public async Task<IActionResult> GetImages([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductImagesQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("filters/{categorySlug}")]
    public async Task<IActionResult> GetFilters([FromRoute] string categorySlug, [FromRoute] string? status, CancellationToken cancellationToken)
    {
        var query = new GetProductFiltersQuery(categorySlug, status);
        var response = await _mediator.Send(query, cancellationToken);
        if (response == null || response.Count == 0)
        {
            return NotFound("No filters found for the specified category.");
        }
        return Ok(response);
    }

    [HttpGet("random/category/{categoryId}")]
    public async Task<IActionResult> GetRandomByCategory(
        [FromRoute] Guid categoryId,
        [FromQuery] int? count = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetRandomProductsByCategoryQuery(categoryId, count, status);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("top")]
    public async Task<IActionResult> GetTopProducts(
        [FromQuery] string? categorySlug = null,
        [FromQuery] int? limit = 10,
        [FromQuery] string? orderBy = "Sales",
        [FromQuery] bool descending = true,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTopProductsQuery(categorySlug, limit, orderBy, descending, status);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<ProductResponse>>.SuccessWithData(response));
    }

    [HttpGet("recommended")]
    public async Task<IActionResult> GetRecommendedProducts(
        [FromQuery] int? limit = 10,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        // Отримуємо ID поточного користувача з токена
        Guid? userId = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }
        }

        var query = new GetRecommendedProductsQuery(userId, limit, status);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<ProductResponse>>.SuccessWithData(response));
    }
}
