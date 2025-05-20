﻿using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Meta;

/// <summary>
/// Команда для завантаження зображення для Meta
/// </summary>
public record UploadMetaImageCommand(
    string EntityType,
    Guid EntityId,
    IFormFile File
) : IRequest<FileUploadResult>;
