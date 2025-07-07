using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.User;

public record UpdateUserCommand(
    Guid Id,
    string? Username,
    string? Email,
    string? Password,
    DateTime? Birthday,
    Role? Role,
    string? Phone,
    Gender? Gender,
    Language? Language,
    string? FirstName,
    string? LastName,
    string? AvatarUrl,
    DateTime? LastSeenAt,
    string? EmailConfirmationToken,
    string? PasswordResetToken,
    DateTime? EmailConfirmedAt,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId
) : IRequest<Unit>;