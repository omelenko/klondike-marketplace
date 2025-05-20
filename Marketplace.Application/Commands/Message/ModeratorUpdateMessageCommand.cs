﻿using MediatR;

namespace Marketplace.Application.Commands.Message;

public record ModeratorUpdateMessageCommand(
    Guid Id,
    string MessageText
) : IRequest<bool>;
