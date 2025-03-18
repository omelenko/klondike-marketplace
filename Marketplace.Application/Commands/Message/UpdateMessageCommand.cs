using MediatR;

namespace Marketplace.Application.Commands.Message;

public record UpdateMessageCommand(
    Guid Id,
    Guid? ChatId,
    Guid? SenderId,
    string? MessageText,
    bool? IsRead
) : IRequest<Unit>;