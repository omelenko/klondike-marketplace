﻿using MediatR;

namespace Marketplace.Application.Commands.User;

public record UpdateUserProfileCommand(
    Guid Id,
    string? Username,
    string? Email,
    DateTime? Birthday
) : IRequest<bool>;
