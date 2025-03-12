using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Requests;

public record StoreUserRequest(
    string Email,
    string Password,
    Role Role
);

public record UpdateUserRequest(
    string? Email,
    string? Password,
    DateTime? Birthday,
    Role? Role,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId
);

