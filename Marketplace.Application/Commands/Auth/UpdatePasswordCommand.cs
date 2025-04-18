using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record UpdatePasswordCommand
(
    Guid Id,
    string CurrentPassword,
    string NewPassword
) : IRequest;
