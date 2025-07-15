using Marketplace.Application.Commands.Address;
using Marketplace.Application.Queries.Address;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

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
        [FromQuery] string? region = null,
        [FromQuery] string? city = null,
        [FromQuery] string? postalCode = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] string? userEmail = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] DateTime? createdAfter = null,
        [FromQuery] DateTime? createdBefore = null,
        CancellationToken cancellationToken = default)
    {
        // Адміністратор може бачити всі адреси
        var query = new GetAllAddressesQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            region,
            city,
            postalCode,
            userId,
            userEmail,
            isActive,
            createdAfter,
            createdBefore);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetAddressByIdQuery(id);
            var response = await _mediator.Send(query, cancellationToken);

            return Ok(response);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Address with ID {id} not found.");
        }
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

            return Ok(new { id, success = true });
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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "An error occurred while deleting the address." });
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

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics(
        [FromQuery] string? region = null,
        [FromQuery] string? city = null,
        [FromQuery] Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllAddressesQuery(
            Region: region,
            City: city,
            UserId: userId,
            PageSize: int.MaxValue); // Отримуємо всі записи для статистики

        var response = await _mediator.Send(query, cancellationToken);

        if (!response.Data.Any())
        {
            return Ok(new {
                totalAddresses = 0,
                activeAddresses = 0,
                inactiveAddresses = 0,
                totalOrders = 0,
                topRegions = new List<object>(),
                topCities = new List<object>()
            });
        }

        var addresses = response.Data;
        var totalAddresses = addresses.Count();
        var activeAddresses = addresses.Count(a => a.IsActive);
        var inactiveAddresses = totalAddresses - activeAddresses;
        var totalOrders = addresses.Sum(a => a.OrdersCount);

        // Топ регіонів
        var topRegions = addresses
            .GroupBy(a => a.Region)
            .Select(g => new { region = g.Key, count = g.Count(), orders = g.Sum(a => a.OrdersCount) })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        // Топ міст
        var topCities = addresses
            .GroupBy(a => new { a.Region, a.City })
            .Select(g => new { region = g.Key.Region, city = g.Key.City, count = g.Count(), orders = g.Sum(a => a.OrdersCount) })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        return Ok(new {
            totalAddresses,
            activeAddresses,
            inactiveAddresses,
            totalOrders,
            topRegions,
            topCities
        });
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteAddressCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new { deletedCount = result, success = true });
    }
}
