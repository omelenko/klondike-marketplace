using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.User;

public record StoreUserCommand(
    string Username,
    string Email,
    string Password,
    Role Role,
    string? Phone = null,
    Gender? Gender = null,
    Language? Language = null,
    string? FirstName = null,
    string? LastName = null,
    DateTime? Birthday = null
) : IRequest<Guid>;

