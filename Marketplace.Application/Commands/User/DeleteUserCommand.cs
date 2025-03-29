using MediatR;

namespace Marketplace.Application.Commands.User;

public record DeleteUserCommand(Guid Id) : IRequest<bool>;
