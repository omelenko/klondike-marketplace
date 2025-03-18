using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.User;

public record UpdateUserCommand(
    Guid Id,
    string? Email,
    string? Password,
    DateTime? Birthday,
    Role? Role,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId
);

