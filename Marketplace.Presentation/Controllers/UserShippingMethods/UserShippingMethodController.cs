using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Marketplace.Application.Queries.ShippingMethod;
using Marketplace.Presentation.Responses;

namespace Marketplace.Presentation.Controllers.UserShippingMethods;

[ApiController]
[Route("api/users/me/shipping-methods")]
[Authorize]
public class UserShippingMethodController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserShippingMethodController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Отримує всі доступні методи доставки для користувача
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetShippingMethods(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetAllShippingMethodQuery(
                filter,
                orderBy,
                descending,
                page,
                pageSize);

            var response = await _mediator.Send(query, cancellationToken);

            return Ok(ApiResponse<object>.SuccessWithData(
                response,
                "Методи доставки отримано успішно."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object>.Failure($"Помилка отримання методів доставки: {ex.Message}"));
        }
    }

    /// <summary>
    /// Отримує конкретний метод доставки за ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetShippingMethodById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetShippingMethodQuery(id);
            var response = await _mediator.Send(query, cancellationToken);

            if (response == null)
            {
                return NotFound(ApiResponse<object>.Failure("Метод доставки не знайдено."));
            }

            return Ok(ApiResponse<object>.SuccessWithData(
                response,
                "Метод доставки отримано успішно."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object>.Failure($"Помилка отримання методу доставки: {ex.Message}"));
        }
    }
}
