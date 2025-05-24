using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.ProductImage;

/// <summary>
/// Команда для завантаження зображення для Meta
/// </summary>
public record UploadProductImageCommand(
    Guid productId,
    IFormFile File
) : IRequest<FileUploadResult>;
