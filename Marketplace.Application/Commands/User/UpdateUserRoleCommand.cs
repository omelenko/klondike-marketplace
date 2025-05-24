﻿﻿using MediatR;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Commands.User;

public record UpdateUserRoleCommand(Guid UserId, string Role) : IRequest<bool>;
