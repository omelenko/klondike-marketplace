using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record LoginCommand
(
    string Username,
    string Password
) : IRequest<AuthResponse>;