﻿using MediatR;

namespace Marketplace.Application.Commands.Message;

public record SendMessageCommand(
    Guid ChatId,
    Guid UserId,
    string MessageText
) : IRequest<Guid>;
