using Marketplace.Application.Commands.Address;
using Marketplace.Application.Queries.Address;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]es")] //api/addresses
[Authorize] // Додаємо атрибут авторизації
public class AddressController : BasicApiController
{
    private readonly IMediator _mediator;

    public AddressController(IMediator mediator)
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
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var query = new GetAllAddressQuery(filter, orderBy, descending, page, pageSize, userId.Value);
        var response = await _mediator.Send(query);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var query = new GetAddressQuery(id);
        var response = await _mediator.Send(query);

        // Перевіряємо, чи адреса належить поточному користувачу
        if (response != null && response.UserId.HasValue && response.UserId.Value != userId.Value)
        {
            return Forbid();
        }

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreAddressCommand command)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId.Value };
        var response = await _mediator.Send(commandWithUserId);

        return response != null ? CreatedAtAction(nameof(GetById), new { id = response }, response) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromBody] UpdateAddressCommand command)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId.Value };

        try
        {
            var response = await _mediator.Send(commandWithUserId);
            return response != null ? Ok(response) : BadRequest();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var command = new DeleteAddressCommand(id, userId.Value);

        try
        {
            var result = await _mediator.Send(command);
            return result ? NoContent() : NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
