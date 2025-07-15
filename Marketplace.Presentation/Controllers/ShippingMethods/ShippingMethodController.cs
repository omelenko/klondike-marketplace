using Marketplace.Application.Queries.ShippingMethod;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.ShippingMethods;

[ApiController]
[Route("api/shipping-methods")]
public class ShippingMethodController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly MarketplaceDbContext _context;

    public ShippingMethodController(IMediator mediator, MarketplaceDbContext context)
    {
        _mediator = mediator;
        _context = context;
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
        var query = new GetAllShippingMethodQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<ShippingMethodResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetShippingMethodQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<ShippingMethodResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Метод доставки не знайдено"));
    }

    [HttpPost("cleanup")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CleanupShippingMethods(CancellationToken cancellationToken)
    {
        try
        {
            // Знаходимо всі методи доставки
            var allMethods = _context.ShippingMethods.ToList();
            var totalCount = allMethods.Count;

            // Знаходимо стандартні методи доставки (по одному кожного типу)
            var standardMethods = new List<ShippingMethod>();

            foreach (Name methodName in Enum.GetValues<Name>())
            {
                var method = allMethods.FirstOrDefault(m => m.Name == methodName);
                if (method != null)
                {
                    standardMethods.Add(method);
                }
            }

            // Знаходимо методи для видалення (всі крім стандартних)
            var methodsToDelete = allMethods.Except(standardMethods).ToList();

            if (methodsToDelete.Any())
            {
                _context.ShippingMethods.RemoveRange(methodsToDelete);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return Ok(ApiResponse.SuccessResponse(
                $"Очищення завершено. Було {totalCount} методів, залишилося {standardMethods.Count} стандартних, видалено {methodsToDelete.Count}"
            ));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Помилка при очищенні методів доставки: {ex.Message}"));
        }
    }
}
