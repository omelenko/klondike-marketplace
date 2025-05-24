using MediatR;

namespace Marketplace.Application.Commands.File;

public record DeleteImageCommand(
    string EntityType,
    Guid Id
) : IRequest<bool>;
