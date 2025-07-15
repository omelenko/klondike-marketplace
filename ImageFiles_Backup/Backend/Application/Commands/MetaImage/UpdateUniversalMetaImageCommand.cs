using Marketplace.Domain.Services;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.MetaImage;

/// <summary>
/// Універсальна команда для оновлення мета-зображення
/// </summary>
public record UpdateUniversalMetaImageCommand(
    string EntityType,
    Guid EntityId,
    IFormFile File
) : IRequest<FileUploadResult>;
