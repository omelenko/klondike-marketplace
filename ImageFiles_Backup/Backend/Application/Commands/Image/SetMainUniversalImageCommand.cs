using MediatR;

namespace Marketplace.Application.Commands.Image;

/// <summary>
/// Універсальна команда для встановлення головного зображення
/// </summary>
public record SetMainUniversalImageCommand(
    string EntityType,
    Guid EntityId,
    Guid ImageId
) : IRequest<bool>;
