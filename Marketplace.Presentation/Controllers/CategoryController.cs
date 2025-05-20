
using Marketplace.Application.Commands.Category;
using Marketplace.Application.Queries.Category;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoryController : BasicApiController
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator)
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
        var query = new GetAllCategoryQuery(filter, orderBy, descending, page, pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{slugOrId}")]
    public async Task<IActionResult> GetBySlugOrId([FromRoute] string slugOrId, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи це Guid (ID) чи slug
        if (Guid.TryParse(slugOrId, out Guid id))
        {
            // Це ID, викликаємо GetById
            var query = new GetCategoryQuery(id);
            var response = await _mediator.Send(query, cancellationToken);
            return response != null ? Ok(response) : NotFound();
        }
        else
        {
            // Це slug, викликаємо GetBySlug
            var query = new GetCategoryBySlugQuery(slugOrId);
            var response = await _mediator.Send(query, cancellationToken);
            return response != null ? Ok(response) : NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreCategoryCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);

        return response != null ? CreatedAtAction(nameof(GetBySlugOrId), new { slugOrId = response }, response) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи ID в URL відповідає ID в команді
        if (id != command.Id)
        {
            return BadRequest(new { success = false, message = "ID в URL не відповідає ID в тілі запиту" });
        }

        var response = await _mediator.Send(command, cancellationToken);

        return response != null ? Ok(response) : BadRequest();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCategoryCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound();
    }

    [HttpGet("{id}/products")]
    public async Task<IActionResult> GetProducts(
        [FromRoute] Guid id,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        // Використовуємо той самий запит, що і в ProductController.GetProductsByCategory
        var query = new Marketplace.Application.Queries.Product.GetProductsByCategoryQuery(
            id, filter, orderBy, descending, page, pageSize);

        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }
}
