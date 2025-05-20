﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.User;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;
