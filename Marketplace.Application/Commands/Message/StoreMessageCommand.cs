using MediatR;

namespace Marketplace.Application.Commands.Message;

public record StoreMessageCommand(
    Guid ChatId,
    Guid SenderId,
    string MessageText
) : IRequest<Guid>;
