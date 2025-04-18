using MediatR;

namespace Marketplace.Application.Commands.Auth;
public record ResetPasswordCommand
(
    Guid Id,
    string Token,
    string NewPassword
) : IRequest;
