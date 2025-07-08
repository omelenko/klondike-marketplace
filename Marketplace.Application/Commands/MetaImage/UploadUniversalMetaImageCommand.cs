using Marketplace.Domain.Services;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.MetaImage;

/// <summary>
/// Універсальна команда для завантаження мета-зображення для будь-якої сутності
/// </summary>
public record UploadUniversalMetaImageCommand(
    string EntityType,
    Guid EntityId,
    IFormFile File
) : IRequest<FileUploadResult>;
