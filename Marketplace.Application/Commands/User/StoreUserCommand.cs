using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.User;

public record StoreUserCommand(
    string Username,
    string Email,
    string Password,
    Role Role
) : IRequest<Guid>;

