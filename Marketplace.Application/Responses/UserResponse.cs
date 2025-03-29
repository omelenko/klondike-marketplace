using Marketplace.Domain.Entities;

namespace Marketplace.Application.Responses;

public record UserResponse(
    Guid Id,
    string Email,
    string Password,
    DateTime Birthday,
    Role Role,
    bool IsApproved,
    DateTime ApprovedAt,
    Guid ApprovedByUserId
);