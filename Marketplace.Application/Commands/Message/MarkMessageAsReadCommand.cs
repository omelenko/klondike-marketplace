﻿using MediatR;

namespace Marketplace.Application.Commands.Message;

public record MarkMessageAsReadCommand(
    Guid ChatId,
    Guid MessageId,
    Guid UserId
) : IRequest<bool>;
