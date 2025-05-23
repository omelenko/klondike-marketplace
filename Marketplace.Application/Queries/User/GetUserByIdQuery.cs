﻿﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.User;

public record GetUserByIdQuery(Guid Id) : IRequest<UserResponse>;
