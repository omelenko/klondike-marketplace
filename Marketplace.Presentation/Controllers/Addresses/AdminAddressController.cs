using Marketplace.Application.Commands.Address;
using Marketplace.Application.Queries.Address;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Addresses;

[ApiController]
[Route("api/admin/addresses")]
[Authorize(Roles = "Admin")]
public class AdminAddressController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminAddressController(IMediator mediator)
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
        // Адміністратор може бачити всі адреси
        var query = new GetAllAddressQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            null); // null означає, що фільтрація за користувачем не застосовується
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetAddressQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreAddressCommand command, CancellationToken cancellationToken)
    {
        // Адміністратор може створювати адреси для будь-якого користувача
        var response = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = response }, new { id = response, success = true });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAddressCommand command, CancellationToken cancellationToken)
    {
        try
        {
            // Переконуємося, що ID з маршруту використовується для команди
            var commandWithId = command with { Id = id };

            // Адміністратор може оновлювати будь-яку адресу
            await _mediator.Send(commandWithId, cancellationToken);

            return Ok(new { id = id, success = true });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        try
        {
            // Адміністратор може видаляти будь-яку адресу
            var command = new DeleteAddressCommand(id, null);
            var result = await _mediator.Send(command, cancellationToken);

            return result ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUserId(
        [FromRoute] Guid userId,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        // Отримання адрес конкретного користувача
        var query = new GetAllAddressQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            userId);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteAddressCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new { deletedCount = result, success = true });
    }
}
