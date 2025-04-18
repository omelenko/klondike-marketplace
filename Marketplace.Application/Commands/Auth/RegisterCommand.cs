using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record RegisterCommand
(
    string Username,
    string Email,
    string Password,
    Role Role
) : IRequest<UserResponse>;