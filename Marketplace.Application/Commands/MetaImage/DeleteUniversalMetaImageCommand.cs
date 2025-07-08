using MediatR;

namespace Marketplace.Application.Commands.MetaImage;

/// <summary>
/// Універсальна команда для видалення мета-зображення
/// </summary>
public record DeleteUniversalMetaImageCommand(
    string EntityType,
    Guid EntityId
) : IRequest<bool>;
