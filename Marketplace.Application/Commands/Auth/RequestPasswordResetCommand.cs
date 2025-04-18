using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record RequestPasswordResetCommand
(
    string Email
) : IRequest;
