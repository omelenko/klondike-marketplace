using MediatR;

namespace Marketplace.Application.Commands.Notification;

public record DeleteNotificationCommand(Guid Id) : IRequest<bool>;
