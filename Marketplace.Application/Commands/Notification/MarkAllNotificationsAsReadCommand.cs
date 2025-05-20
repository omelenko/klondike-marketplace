﻿using MediatR;

namespace Marketplace.Application.Commands.Notification;

public record MarkAllNotificationsAsReadCommand(Guid UserId) : IRequest<int>;
