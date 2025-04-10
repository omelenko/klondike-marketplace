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
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId
) : IRequest<Unit>;