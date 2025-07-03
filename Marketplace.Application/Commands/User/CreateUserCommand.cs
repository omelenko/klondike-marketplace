﻿﻿using MediatR;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.User;

public record CreateUserCommand(
    string Username,
    string Email,
    string Password,
    Role Role = Role.Buyer,
    string? Phone = null,
    Gender? Gender = null,
    Language? Language = null,
    string? FirstName = null,
    string? LastName = null) : IRequest<Guid>;
    Role Role = Role.Buyer,
    DateTime? Birthday = null,
    Guid? CreatedByUserId = null) : IRequest<Guid>;
