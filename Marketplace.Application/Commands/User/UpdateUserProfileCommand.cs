﻿using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.User;

public record UpdateUserProfileCommand(
    Guid Id,
    string? Username,
    string? Email,
    DateTime? Birthday,
    string? Phone,
    Gender? Gender,
    Language? Language,
    string? FirstName,
    string? LastName,
    string? AvatarUrl
) : IRequest<bool>;
