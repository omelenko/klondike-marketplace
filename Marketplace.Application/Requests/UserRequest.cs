using Marketplace.Domain.Entities;

namespace Marketplace.Application.Requests;

public record StoreUserRequest(
    string Email,
    string Password,
    Role Role
);

public record UpdateUserRequest(
    Guid Id,
    string? Email,
    string? Password,
    DateTime? Birthday,
    Role? Role,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId
);

