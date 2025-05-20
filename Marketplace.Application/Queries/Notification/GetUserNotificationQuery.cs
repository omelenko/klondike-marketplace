﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Notification;

public record GetUserNotificationQuery(Guid NotificationId, Guid UserId) : IRequest<NotificationResponse>;
