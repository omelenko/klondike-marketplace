using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Notification;

public record GetNotificationQuery(Guid Id) : IRequest<NotificationResponse>;
