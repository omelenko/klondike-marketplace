﻿using MediatR;

namespace Marketplace.Application.Commands.Notification;

public record MarkNotificationAsReadCommand(Guid NotificationId, Guid UserId) : IRequest<bool>;
