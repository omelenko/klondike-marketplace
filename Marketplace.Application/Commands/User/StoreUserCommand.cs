using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.User;

public record StoreUserCommand(
    string Email,
    string Password,
    Role Role
);

