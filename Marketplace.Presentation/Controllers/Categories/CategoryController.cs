using Marketplace.Application.Queries.Category;
using Marketplace.Application.Queries.Product;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Categories;

[ApiController]
[Route("api/categories")]
public class CategoryController : BasicApiController
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllCategoryQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("root")]
    public async Task<IActionResult> GetRootCategories(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string? include = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetRootCategoriesQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            include);

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCategoryQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(
        [FromRoute] string slug,
        [FromQuery] string? include = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCategoryBySlugQuery(slug, include);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("{slug}/subcategories")]
    public async Task<IActionResult> GetSubcategories(
        [FromRoute] string slug,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string? include = null,
        CancellationToken cancellationToken = default)
    {
        // Спочатку отримуємо категорію за slug
        var categoryQuery = new GetCategoryBySlugQuery(slug);
        var category = await _mediator.Send(categoryQuery, cancellationToken);

        if (category == null)
            return NotFound();

        // Отримуємо підкатегорії
        var query = new GetSubcategoriesQuery(
            category.Id,
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            include);

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{slug}/products")]
    public async Task<IActionResult> GetProducts(
        [FromRoute] string slug,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] string? status = null,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string? include = null,
        CancellationToken cancellationToken = default)
    {
        // Спочатку отримуємо категорію за slug
        var categoryQuery = new GetCategoryBySlugQuery(slug);
        var category = await _mediator.Send(categoryQuery, cancellationToken);

        if (category == null)
            return NotFound();

        // Отримуємо продукти категорії
        var query = new GetProductsByCategoryQuery(
            category.Id,
            filter,
            orderBy,
            status,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{slug}/products/random")]
    public async Task<IActionResult> GetRandomProducts(
        [FromRoute] string slug,
        [FromQuery] int? count = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        // Спочатку отримуємо категорію за slug
        var categoryQuery = new GetCategoryBySlugQuery(slug);
        var category = await _mediator.Send(categoryQuery, cancellationToken);

        if (category == null)
            return NotFound();

        // Отримуємо рандомні продукти категорії
        var query = new GetRandomProductsByCategoryQuery(category.Id, count, status);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }
}
