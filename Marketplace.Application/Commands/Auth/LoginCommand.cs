using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

/// <summary>
/// Command for user login
/// </summary>
/// <param name="Email">Email of the user</param>
/// <param name="Password">User's password</param>
public record LoginCommand
(
    string Email,
    string Password
) : IRequest<AuthResponse>;