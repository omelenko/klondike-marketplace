
using Marketplace.Application.Commands.ProductImage;
using Marketplace.Application.Queries.ProductImage;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class ProductImageController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductImageController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null)
    {
        var query = new GetAllProductImageQuery(filter, orderBy, descending, page, pageSize);
        var response = await _mediator.Send(query);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var query = new GetProductImageQuery(id);
        var response = await _mediator.Send(query);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreProductImageCommand command)
    {
        var response = await _mediator.Send(command);

        return response != null ? CreatedAtAction(nameof(GetById), new { id = response }, response) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromBody] UpdateProductImageCommand command)
    {
        var response = await _mediator.Send(command);

        return response != null ? Ok(response) : BadRequest();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var command = new DeleteProductImageCommand(id);
        var result = await _mediator.Send(command);

        return result ? NoContent() : NotFound();
    }
}
