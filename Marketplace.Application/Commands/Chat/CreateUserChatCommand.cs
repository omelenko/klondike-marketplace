﻿using MediatR;

namespace Marketplace.Application.Commands.Chat;

public record CreateUserChatCommand(
    Guid UserId,
    Guid RecipientId,
    Guid? CompanyId = null
) : IRequest<Guid>;
