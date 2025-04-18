using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Commands.Auth;

public record GoogleLoginCommand
(
    string idToken
) : IRequest<AuthResponse>;
