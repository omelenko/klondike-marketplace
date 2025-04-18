using MediatR;

namespace Marketplace.Application.Commands.Auth;
public record ConfirmEmailCommand
(
    Guid Id,
    string Token
) : IRequest;
