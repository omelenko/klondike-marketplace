using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Notification;

public record GetAllNotificationQuery() : IRequest<List<NotificationResponse>>;
