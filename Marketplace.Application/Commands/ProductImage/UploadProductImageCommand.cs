﻿using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.ProductImage;

/// <summary>
/// Команда для завантаження зображення продукту
/// </summary>
public record UploadProductImageCommand(
    Guid ProductId,
    IFormFile File
) : IRequest<FileUploadResult>;
