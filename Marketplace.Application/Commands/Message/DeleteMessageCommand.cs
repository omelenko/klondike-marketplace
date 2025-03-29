using MediatR;

namespace Marketplace.Application.Commands.Message;

public record DeleteMessageCommand(Guid Id) : IRequest<bool>;
