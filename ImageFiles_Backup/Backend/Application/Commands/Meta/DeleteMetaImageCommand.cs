using MediatR;

namespace Marketplace.Application.Commands.Meta;

public record DeleteMetaImageCommand(
    string EntityType,
    Guid Id
) : IRequest<bool>;
