﻿using Marketplace.Application.Commands.User;
using Marketplace.Application.Queries.User;
using Marketplace.Application.Queries.Order;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin,Moderator")]
[Route("api/admin/users")]
public class AdminUserController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminUserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] string? search = null,
        [FromQuery] string? role = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAdminUsersQuery(
            search,
            role,
            orderBy,
            descending,
            page,
            pageSize);

        var response = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<UserDto>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(ApiResponse<UserResponse>.SuccessWithData(response)) : NotFound(ApiResponse.Failure("User not found"));
    }

    [HttpGet("{id}/detailed")]
    public async Task<IActionResult> GetDetailedUserById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetDetailedUserByIdQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(ApiResponse<DetailedUserResponse>.SuccessWithData(response)) : NotFound(ApiResponse.Failure("User not found"));
    }

    [HttpGet("{id}/orders")]
    public async Task<IActionResult> GetUserOrders(
        [FromRoute] Guid id,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetOrdersByUserIdQuery(
            id,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<OrderResponse>>.SuccessWithData(response));
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        // Модератори не можуть призначати роль адміністратора
        if (User.IsInRole("Moderator") && command.Role == Domain.Entities.Role.Admin)
        {
            return Forbid("Модератори не можуть призначати роль адміністратора");
        }

        // Add current user ID to the command for auto-approval
        var currentUserId = GetCurrentUserId();
        var commandWithCreator = command with { CreatedByUserId = currentUserId };

        var userId = await _mediator.Send(commandWithCreator, cancellationToken);
        return CreatedAtAction(nameof(GetUserById), new { id = userId }, ApiResponse<Guid>.SuccessWithData(userId));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser([FromRoute] Guid id, [FromBody] UpdateUserCommand command, CancellationToken cancellationToken)
    {
        // Модератори не можуть редагувати адміністраторів
        if (User.IsInRole("Moderator"))
        {
            var userQuery = new GetUserByIdQuery(id);
            var targetUser = await _mediator.Send(userQuery, cancellationToken);
            if (targetUser?.Role == Domain.Entities.Role.Admin)
            {
                return Forbid("Модератори не можуть редагувати адміністраторів");
            }
        }

        var commandWithId = command with { Id = id };
        await _mediator.Send(commandWithId, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("User updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        // Модератори не можуть видаляти адміністраторів
        if (User.IsInRole("Moderator"))
        {
            var userQuery = new GetUserByIdQuery(id);
            var targetUser = await _mediator.Send(userQuery, cancellationToken);
            if (targetUser?.Role == Domain.Entities.Role.Admin)
            {
                return Forbid("Модератори не можуть видаляти адміністраторів");
            }
        }

        var command = new DeleteUserCommand(id);
        await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("User deleted successfully"));
    }

    [HttpPatch("{id}/role")]
    public async Task<IActionResult> UpdateUserRole([FromRoute] Guid id, [FromBody] UpdateUserRoleCommand command, CancellationToken cancellationToken)
    {
        // Модератори не можуть змінювати ролі адміністраторів або призначати роль адміністратора
        if (User.IsInRole("Moderator"))
        {
            var userQuery = new GetUserByIdQuery(id);
            var targetUser = await _mediator.Send(userQuery, cancellationToken);
            if (targetUser?.Role == Domain.Entities.Role.Admin || command.Role == "Admin")
            {
                return Forbid("Модератори не можуть змінювати ролі адміністраторів або призначати роль адміністратора");
            }
        }

        var commandWithId = command with { UserId = id };
        await _mediator.Send(commandWithId, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("User role updated successfully"));
    }
}
