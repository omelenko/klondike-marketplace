using MediatR;

namespace Marketplace.Application.Commands.Notification;

public record StoreNotificationCommand(
    Guid UserId,
    string Title,
    string Text
) : IRequest<Guid>;
