using MediatR;

namespace Marketplace.Application.Commands.Notification;

public record UpdateNotificationCommand(
    Guid Id,
    Guid? UserId,
    string? Title,
    string? Text,
    bool? IsRead
) : IRequest<Unit>;