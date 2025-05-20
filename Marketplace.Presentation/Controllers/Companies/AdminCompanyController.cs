﻿using Marketplace.Application.Commands.Company;
using Marketplace.Application.Commands.CompanySchedule;
using Marketplace.Application.Commands.Meta;
using Marketplace.Application.Queries.Company;
using Marketplace.Application.Queries.CompanySchedule;
using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Companies;

[ApiController]
[Authorize(Roles = "Admin")]
public class AdminCompanyController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminCompanyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Route("api/admin/companies")]
    public async Task<IActionResult> GetAllCompanies(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllCompanyQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    [Route("api/admin/companies/{id}")]
    public async Task<IActionResult> GetCompanyById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCompanyQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    [Route("api/admin/companies")]
    public async Task<IActionResult> CreateCompany([FromBody] StoreCompanyCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);

        return response != null ? CreatedAtAction(nameof(GetCompanyById), new { id = response }, new { id = response, success = true }) : BadRequest();
    }

    [HttpPut]
    [Route("api/admin/companies/{id}")]
    public async Task<IActionResult> UpdateCompany([FromRoute] Guid id, [FromBody] UpdateCompanyCommand command, CancellationToken cancellationToken)
    {
        // Переконуємося, що ID з маршруту використовується для команди
        var commandWithId = command with { Id = id };
        await _mediator.Send(commandWithId, cancellationToken);

        return Ok(new { id = id, success = true });
    }

    [HttpDelete]
    [Route("api/admin/companies/{id}")]
    public async Task<IActionResult> DeleteCompany([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCompanyCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound();
    }

    [HttpGet]
    [Route("api/admin/companies/{id}/schedule")]
    public async Task<IActionResult> GetCompanySchedule([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCompanyScheduleQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpPost]
    [Route("api/admin/companies/{id}/schedule")]
    public async Task<IActionResult> CreateCompanySchedule([FromRoute] Guid id, [FromBody] StoreCompanyScheduleCommand command, CancellationToken cancellationToken)
    {
        // Переконуємося, що ID компанії з маршруту використовується для команди
        var commandWithCompanyId = command with { CompanyId = id };
        var response = await _mediator.Send(commandWithCompanyId, cancellationToken);

        return response != null ? Ok(new { id = response, success = true }) : BadRequest();
    }

    [HttpPut]
    [Route("api/admin/companies/{companyId}/schedule/{id}")]
    public async Task<IActionResult> UpdateCompanySchedule([FromRoute] Guid companyId, [FromRoute] Guid id, [FromBody] UpdateCompanyScheduleCommand command, CancellationToken cancellationToken)
    {
        // Переконуємося, що ID з маршруту використовується для команди
        var commandWithIds = command with { Id = id, CompanyId = companyId };
        await _mediator.Send(commandWithIds, cancellationToken);

        return Ok(new { id = id, success = true });
    }

    [HttpDelete]
    [Route("api/admin/companies/{companyId}/schedule/{id}")]
    public async Task<IActionResult> DeleteCompanySchedule([FromRoute] Guid companyId, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCompanyScheduleCommand(id, companyId);
        var result = await _mediator.Send(command, cancellationToken);

        return result ? NoContent() : NotFound();
    }
}
