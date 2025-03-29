using MediatR;

namespace Marketplace.Application.Commands.Chat;

public record DeleteChatCommand(Guid Id) : IRequest<bool>;
