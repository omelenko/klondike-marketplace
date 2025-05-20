﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.User;

public record GetUserPublicQuery(Guid Id) : IRequest<UserPublicDto>;
