using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Company;

/// <summary>
/// Команда для завантаження зображення компанії
/// </summary>
public record UploadCompanyImageCommand(
    Guid CompanyId,
    IFormFile File
) : IRequest<FileUploadResult>;
