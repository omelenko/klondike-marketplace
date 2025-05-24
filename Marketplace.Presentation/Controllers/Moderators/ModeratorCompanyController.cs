using Marketplace.Application.Commands.Company;
using Marketplace.Application.Queries.Company;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Moderators;

[ApiController]
[Route("api/moderators/companies")]
[Authorize(Roles = "Admin, Moderator")]
public class ModeratorCompanyController : BasicApiController
{
    private readonly IMediator _mediator;

    public ModeratorCompanyController(IMediator mediator)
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
        var query = new GetPendingCompaniesQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<CompanyResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCompanyQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<CompanyResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Компанію не знайдено."));
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveCompany([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var command = new ModeratorApproveCompanyCommand(id, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Компанію успішно схвалено."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або не може бути схвалена."));
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectCompany([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new ModeratorRejectCompanyCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Компанію успішно відхилено."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або не може бути відхилена."));
    }

    [HttpPost("bulk-approve")]
    public async Task<IActionResult> BulkApproveCompanies(
        [FromBody] ModeratorBulkApproveCompaniesCommand command,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var commandWithModeratorId = command with { ModeratorId = userId };
        var result = await _mediator.Send(commandWithModeratorId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { approvedCount = result },
            $"Успішно схвалено {result} компаній."));
    }

    [HttpPost("bulk-reject")]
    public async Task<IActionResult> BulkRejectCompanies(
        [FromBody] ModeratorBulkRejectCompaniesCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(
            new { rejectedCount = result },
            $"Успішно відхилено {result} компаній."));
    }
}
