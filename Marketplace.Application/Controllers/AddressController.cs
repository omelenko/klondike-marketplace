
using Marketplace.Application.Commands.Address;
using Marketplace.Application.Queries.Address;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AddressController : ControllerBase
{
    private readonly IMediator _mediator;

    public AddressController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllAddressQuery();
        var response = await _mediator.Send(query);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var query = new GetAddressQuery(id);
        var response = await _mediator.Send(query);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreAddressCommand command)
    {
        var response = await _mediator.Send(command);

        return response != null ? CreatedAtAction(nameof(GetById), new { id = response }, response) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAddressCommand command)
    {
        var commandWithId = new UpdateAddressCommand(id, command.Region, command.City, command.Street, command.PostalCode);
        var response = await _mediator.Send(commandWithId);

        return response != null ? Ok(response) : BadRequest();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var command = new DeleteAddressCommand(id);
        var result = await _mediator.Send(command);

        return result ? NoContent() : NotFound();
    }
}
