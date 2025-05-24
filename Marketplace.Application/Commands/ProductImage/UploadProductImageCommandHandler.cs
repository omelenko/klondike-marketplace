using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.Services;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Commands.ProductImage;

/// <summary>
/// Обробник команди для завантаження зображення для Product
/// </summary>
public class UploadProductImageCommandHandler : IRequestHandler<UploadProductImageCommand, FileUploadResult>
{
    private readonly string _baseUrl;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductImageRepository _productImageRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IFileService _fileService;
    private readonly ILogger<UploadProductImageCommandHandler> _logger;

    public UploadProductImageCommandHandler(
        IConfiguration configuration,
        ICategoryRepository categoryRepository,
        IProductImageRepository productRepository,
        ICompanyRepository companyRepository,
        IFileService fileService,
        ILogger<UploadProductImageCommandHandler> logger)
    {
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
        _categoryRepository = categoryRepository;
        _productImageRepository = productRepository;
        _companyRepository = companyRepository;
        _fileService = fileService;
        _logger = logger;
    }

    public async Task<FileUploadResult> Handle(UploadProductImageCommand request, CancellationToken cancellationToken)
    {
        var product = new Domain.Entities.ProductImage(productId: request.productId, new Url("http://example.com"));

        // Завантажуємо файл
        var file = await _fileService.SaveFileAsync(
            request.File.OpenReadStream(),
            request.File.FileName,
            request.File.ContentType,
            $"images/product/{request.productId}/{product.Id}",
            cancellationToken);

        var imageUrl = $"{_baseUrl}/{file}";

        product.Update(new Url(imageUrl));


        //var productImage = productImages.FirstOrDefault(x => x.Id == request.imageId);

        //if (productImage == null)
        //{
        await _productImageRepository.AddAsync(product, cancellationToken);
        //}
        //else
        //{
        //    productImage.Update(new Url(imageUrl));
        //    await _productImageRepository.UpdateAsync(productImage, cancellationToken);
        //}

        // Повертаємо результат
        return new FileUploadResult
        {
            FileUrl = imageUrl,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType,
            Size = request.File.Length
        };
    }
}
