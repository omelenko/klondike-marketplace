using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record UpdateProfileCommand
(
    Guid Id,
    string? Username,
    string? Email,
    string? Password,
    DateTime? Birthday,
    Role? Role,
    bool? IsApproved,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId
) : IRequest<UserResponse>;
