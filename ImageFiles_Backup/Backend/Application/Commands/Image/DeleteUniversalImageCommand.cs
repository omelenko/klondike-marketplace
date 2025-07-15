using MediatR;

namespace Marketplace.Application.Commands.Image;

/// <summary>
/// Універсальна команда для видалення зображення
/// </summary>
public record DeleteUniversalImageCommand(
    string EntityType,
    Guid EntityId,
    string ImageType = "main",
    Guid? ImageId = null
) : IRequest<bool>;
