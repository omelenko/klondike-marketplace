﻿using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record PatchProfileCommand
(
    Guid Id,
    string? Username = null,
    string? Email = null,
    DateTime? Birthday = null
) : IRequest<UserDto>;
