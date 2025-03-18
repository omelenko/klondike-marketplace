using MediatR;

namespace Marketplace.Application.Commands.Notification;

public record UpdateNotificationCommand(
    Guid Id,
    Guid? UserId,
    string? Title,
    bool? IsRead
) : IRequest<Unit>;