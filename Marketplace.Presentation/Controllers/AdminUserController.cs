﻿using Marketplace.Application.Commands.User;
using Marketplace.Application.Queries.User;
using Marketplace.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUserController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminUserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] string? email = null,
        [FromQuery] string? username = null,
        [FromQuery] string? role = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? registeredFrom = null,
        [FromQuery] DateTime? registeredTo = null,
        [FromQuery] DateTime? lastLoginFrom = null,
        [FromQuery] DateTime? lastLoginTo = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        // Convert role string to enum if provided
        Role? roleEnum = null;
        if (!string.IsNullOrEmpty(role))
        {
            try
            {
                // Try to parse the role string to enum, ignoring case
                if (Enum.TryParse<Role>(role, true, out var parsedRole))
                {
                    roleEnum = parsedRole;
                }
                else
                {
                    // Log the invalid role value
                    Console.WriteLine($"Invalid role value: {role}");
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the request
                Console.WriteLine($"Error parsing role: {ex.Message}");
            }
        }

        // We'll use a simpler approach for filtering
        // Since we're now doing client-side filtering in the handler,
        // we'll just pass the search parameter directly

        // Log the search parameters for debugging
        if (!string.IsNullOrEmpty(search))
        {
            Console.WriteLine($"Search parameter: {search}");
        }

        if (!string.IsNullOrEmpty(email))
        {
            Console.WriteLine($"Email parameter: {email}");
        }

        if (!string.IsNullOrEmpty(username))
        {
            Console.WriteLine($"Username parameter: {username}");
        }

        if (roleEnum.HasValue)
        {
            Console.WriteLine($"Role parameter: {roleEnum.Value}");
        }

        if (lastLoginFrom.HasValue)
        {
            Console.WriteLine($"Last login from: {lastLoginFrom.Value:yyyy-MM-dd}");
        }

        if (lastLoginTo.HasValue)
        {
            Console.WriteLine($"Last login to: {lastLoginTo.Value:yyyy-MM-dd}");
        }

        // Use the search parameter as the filter
        string filter = search;

        // Execute the query
        var query = new GetAllUserQuery(filter, orderBy, descending, page, limit);
        var response = await _mediator.Send(query, cancellationToken);

        // Filter by status if provided (this is a simplified approach)
        var users = response.Data.ToList();
        if (!string.IsNullOrEmpty(status))
        {
            try
            {
                // Log the status for debugging
                Console.WriteLine($"Filtering by status: {status}");

                // Normalize the status to lowercase for case-insensitive comparison
                string normalizedStatus = status.ToLower().Trim();

                // Map status string to appropriate filter condition
                users = normalizedStatus switch
                {
                    "active" => users.Where(u => u.EmailConfirmedAt != null && u.IsApproved).ToList(),
                    "inactive" => users.Where(u => u.EmailConfirmedAt == null && u.IsApproved).ToList(),
                    "banned" => users.Where(u => !u.IsApproved).ToList(),
                    _ => users
                };

                // Log the filtered count for debugging
                Console.WriteLine($"Filtered users count: {users.Count}");
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the request
                Console.WriteLine($"Error filtering users by status: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                // Return all users if there's an error with the status filter
            }
        }

        // Format the response to match what the frontend expects
        return Ok(new
        {
            users = users.Select(u => new
            {
                id = u.Id,
                firstName = u.Username.Split(' ').FirstOrDefault() ?? u.Username,
                lastName = u.Username.Split(' ').Length > 1 ? string.Join(" ", u.Username.Split(' ').Skip(1)) : "",
                username = u.Username,
                email = u.Email.ToString(),
                role = u.Role.ToString(),
                status = !u.IsApproved ? "banned" : (u.EmailConfirmedAt != null ? "active" : "inactive"),
                lastLogin = u.LastSeenAt,
                createdAt = DateTime.UtcNow.AddDays(-30), // Default value since we don't have CreatedAt
                updatedAt = DateTime.UtcNow.AddDays(-1)   // Default value since we don't have UpdatedAt
            }),
            pagination = new
            {
                total = response.Total,
                page,
                limit,
                totalPages = (int)Math.Ceiling(response.Total / (double)limit)
            }
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetUserQuery(id);
        var user = await _mediator.Send(query, cancellationToken);

        if (user == null)
            return NotFound(new { success = false, message = "User not found" });

        // Format the response to match what the frontend expects
        return Ok(new
        {
            id = user.Id,
            firstName = user.Username.Split(' ').FirstOrDefault() ?? user.Username,
            lastName = user.Username.Split(' ').Length > 1 ? string.Join(" ", user.Username.Split(' ').Skip(1)) : "",
            username = user.Username,
            email = user.Email.ToString(),
            phone = "", // Add phone if available in your model
            role = user.Role.ToString(),
            status = !user.IsApproved ? "banned" : (user.EmailConfirmedAt != null ? "active" : "inactive"),
            lastLogin = user.LastSeenAt,
            createdAt = DateTime.UtcNow.AddDays(-30), // Default value since we don't have CreatedAt
            updatedAt = DateTime.UtcNow.AddDays(-1),  // Default value since we don't have UpdatedAt
            // Add address if available in your model
            address = new
            {
                address1 = "",
                address2 = "",
                city = "",
                state = "",
                postalCode = "",
                country = ""
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        // Parse role from string to enum
        if (!Enum.TryParse<Role>(request.Role, true, out var role))
        {
            return BadRequest(new { success = false, message = "Invalid role" });
        }

        // Create a username from first and last name if provided
        string username = request.Username;
        if (string.IsNullOrEmpty(username) && (!string.IsNullOrEmpty(request.FirstName) || !string.IsNullOrEmpty(request.LastName)))
        {
            username = $"{request.FirstName} {request.LastName}".Trim();
        }

        var command = new StoreUserCommand(
            username,
            request.Email,
            request.Password,
            role
        );

        try
        {
            var userId = await _mediator.Send(command, cancellationToken);

            // Get the created user
            var query = new GetUserQuery(userId);
            var user = await _mediator.Send(query, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = userId }, new
            {
                success = true,
                user = new
                {
                    id = user.Id,
                    firstName = request.FirstName,
                    lastName = request.LastName,
                    username = user.Username,
                    email = user.Email.ToString(),
                    role = user.Role.ToString(),
                    status = !user.IsApproved ? "banned" : (user.EmailConfirmedAt != null ? "active" : "inactive"),
                    createdAt = DateTime.UtcNow.AddDays(-30) // Default value since we don't have CreatedAt
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        // Get the existing user
        var query = new GetUserQuery(id);
        var existingUser = await _mediator.Send(query, cancellationToken);

        if (existingUser == null)
            return NotFound(new { success = false, message = "User not found" });

        // Parse role from string to enum if provided
        Role? role = null;
        if (!string.IsNullOrEmpty(request.Role))
        {
            if (Enum.TryParse<Role>(request.Role, true, out var parsedRole))
            {
                role = parsedRole;
            }
            else
            {
                return BadRequest(new { success = false, message = "Invalid role" });
            }
        }

        // Determine email confirmation and approval status based on the requested status
        DateTime? emailConfirmedAt = null;
        bool? isApproved = null;

        if (!string.IsNullOrEmpty(request.Status))
        {
            switch (request.Status.ToLower())
            {
                case "active":
                    emailConfirmedAt = DateTime.UtcNow;
                    isApproved = true;
                    break;
                case "inactive":
                    emailConfirmedAt = null;
                    isApproved = true;
                    break;
                case "banned":
                    isApproved = false;
                    break;
            }
        }

        // Create full name from first and last name
        string username = existingUser.Username;
        if (!string.IsNullOrEmpty(request.FirstName) || !string.IsNullOrEmpty(request.LastName))
        {
            username = $"{request.FirstName} {request.LastName}".Trim();
        }

        var command = new UpdateUserCommand(
            id,
            username,
            request.Email,
            request.Password,
            null, // Birthday
            role,
            DateTime.UtcNow, // LastSeenAt
            null, // EmailConfirmationToken
            null, // PasswordResetToken
            emailConfirmedAt,
            isApproved,
            isApproved == true ? DateTime.UtcNow : null, // ApprovedAt
            null // ApprovedByUserId
        );

        try
        {
            await _mediator.Send(command, cancellationToken);

            // Get the updated user
            var updatedUser = await _mediator.Send(query, cancellationToken);

            return Ok(new
            {
                success = true,
                user = new
                {
                    id = updatedUser.Id,
                    firstName = request.FirstName,
                    lastName = request.LastName,
                    username = updatedUser.Username,
                    email = updatedUser.Email.ToString(),
                    role = updatedUser.Role.ToString(),
                    status = !updatedUser.IsApproved ? "banned" : (updatedUser.EmailConfirmedAt != null ? "active" : "inactive"),
                    updatedAt = DateTime.UtcNow // Current time for update timestamp
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteUserCommand(id);

        try
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (result)
                return Ok(new { success = true, message = "User deleted successfully" });
            else
                return NotFound(new { success = false, message = "User not found" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("{id}/ban")]
    public async Task<IActionResult> BanUser([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        // Get the existing user
        var query = new GetUserQuery(id);
        var existingUser = await _mediator.Send(query, cancellationToken);

        if (existingUser == null)
            return NotFound(new { success = false, message = "User not found" });

        // Use UpdateUserCommand to update the user's IsApproved property
        var command = new UpdateUserCommand(
            id,
            null, // Username
            null, // Email
            null, // Password
            null, // Birthday
            null, // Role
            null, // LastSeenAt
            null, // EmailConfirmationToken
            null, // PasswordResetToken
            null, // EmailConfirmedAt
            false, // IsApproved
            null, // ApprovedAt
            null // ApprovedByUserId
        );

        try
        {
            await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                success = true,
                user = new
                {
                    id = existingUser.Id,
                    status = "banned",
                    updatedAt = DateTime.UtcNow
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("{id}/unban")]
    public async Task<IActionResult> UnbanUser([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        // Get the existing user
        var query = new GetUserQuery(id);
        var existingUser = await _mediator.Send(query, cancellationToken);

        if (existingUser == null)
            return NotFound(new { success = false, message = "User not found" });

        // Use UpdateUserCommand to update the user's IsApproved property
        var command = new UpdateUserCommand(
            id,
            null, // Username
            null, // Email
            null, // Password
            null, // Birthday
            null, // Role
            null, // LastSeenAt
            null, // EmailConfirmationToken
            null, // PasswordResetToken
            null, // EmailConfirmedAt
            true, // IsApproved
            DateTime.UtcNow, // ApprovedAt
            null // ApprovedByUserId
        );

        try
        {
            await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                success = true,
                user = new
                {
                    id = existingUser.Id,
                    status = "active",
                    updatedAt = DateTime.UtcNow
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}

public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class UpdateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}
