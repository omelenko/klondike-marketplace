using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.File;

/// <summary>
/// Команда для завантаження зображення для Meta
/// </summary>
public record UploadImageCommand(
    string EntityType,
    Guid EntityId,
    IFormFile File
) : IRequest<FileUploadResult>;
