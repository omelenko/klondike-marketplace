using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.Services;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.Company;

/// <summary>
/// Обробник команди для завантаження зображення компанії
/// </summary>
public class UploadCompanyImageCommandHandler : IRequestHandler<UploadCompanyImageCommand, FileUploadResult>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IFileService _fileService;
    private readonly ILogger<UploadCompanyImageCommandHandler> _logger;

    public UploadCompanyImageCommandHandler(
        ICompanyRepository companyRepository,
        IFileService fileService,
        ILogger<UploadCompanyImageCommandHandler> logger)
    {
        _companyRepository = companyRepository;
        _fileService = fileService;
        _logger = logger;
    }

    public async Task<FileUploadResult> Handle(UploadCompanyImageCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує компанія
        var company = await _companyRepository.GetByIdAsync(request.CompanyId, cancellationToken);
        if (company == null)
        {
            throw new InvalidOperationException($"Компанію з ID {request.CompanyId} не знайдено.");
        }

        // Завантажуємо файл
        var fileUrl = await _fileService.SaveFileAsync(
            request.File.OpenReadStream(),
            request.File.FileName,
            request.File.ContentType,
            $"companies/{request.CompanyId}",
            cancellationToken);

        // Оновлюємо зображення компанії
        company.UpdateImage(new Url(fileUrl));

        // Зберігаємо зміни
        await _companyRepository.UpdateAsync(company, cancellationToken);

        // Повертаємо результат
        return new FileUploadResult
        {
            FileUrl = fileUrl,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType,
            Size = request.File.Length
        };
    }
}
