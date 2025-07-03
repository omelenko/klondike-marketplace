﻿﻿using MediatR;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.User;

public record CreateUserCommand(
    string Username,
    string Email,
    string Password,
    Role Role = Role.Buyer,
    DateTime? Birthday = null,
    Guid? CreatedByUserId = null) : IRequest<Guid>;
