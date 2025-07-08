using Marketplace.Domain.Services;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Image;

/// <summary>
/// Універсальна команда для завантаження множинних зображень
/// </summary>
public record UploadMultipleUniversalImagesCommand(
    string EntityType,
    Guid EntityId,
    IFormFileCollection Files
) : IRequest<List<FileUploadResult>>;
