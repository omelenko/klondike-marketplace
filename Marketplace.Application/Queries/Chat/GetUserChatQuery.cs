﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Chat;

public record GetUserChatQuery(Guid ChatId, Guid UserId) : IRequest<ChatResponse>;
