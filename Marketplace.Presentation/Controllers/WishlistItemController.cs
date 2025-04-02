
using Marketplace.Application.Commands.WishlistItem;
using Marketplace.Application.Queries.WishlistItem;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class WishlistItemController : ControllerBase
{
    private readonly IMediator _mediator;

    public WishlistItemController(IMediator mediator)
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
        var query = new GetAllWishlistItemQuery(filter, orderBy, descending, page, pageSize);
        var response = await _mediator.Send(query);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var query = new GetWishlistItemQuery(id);
        var response = await _mediator.Send(query);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreWishlistItemCommand command)
    {
        var response = await _mediator.Send(command);

        return response != null ? CreatedAtAction(nameof(GetById), new { id = response }, response) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromBody] UpdateWishlistItemCommand command)
    {
        var response = await _mediator.Send(command);

        return response != null ? Ok(response) : BadRequest();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var command = new DeleteWishlistItemCommand(id);
        var result = await _mediator.Send(command);

        return result ? NoContent() : NotFound();
    }
}
