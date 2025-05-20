﻿using Marketplace.Application.Queries.User;
using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Users;

[ApiController]
[Route("api/users")]
public class UserPublicController : BasicApiController
{
    private readonly IMediator _mediator;

    public UserPublicController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}/public")]
    public async Task<IActionResult> GetPublicProfile([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetUserPublicQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }
}
