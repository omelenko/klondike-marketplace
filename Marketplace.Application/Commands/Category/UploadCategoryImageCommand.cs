using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Category;

/// <summary>
/// Команда для завантаження зображення категорії
/// </summary>
public record UploadCategoryImageCommand(
    Guid CategoryId,
    IFormFile File
) : IRequest<FileUploadResult>;
