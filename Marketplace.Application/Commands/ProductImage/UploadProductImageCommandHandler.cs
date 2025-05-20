﻿using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.Services;
using Marketplace.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Marketplace.Application.Commands.ProductImage;

/// <summary>
/// Обробник команди для завантаження зображення продукту
/// </summary>
public class UploadProductImageCommandHandler : IRequestHandler<UploadProductImageCommand, FileUploadResult>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;
    private readonly IFileService _fileService;
    private readonly ILogger<UploadProductImageCommandHandler> _logger;

    public UploadProductImageCommandHandler(
        IProductRepository productRepository,
        IProductImageRepository productImageRepository,
        IFileService fileService,
        ILogger<UploadProductImageCommandHandler> logger)
    {
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
        _fileService = fileService;
        _logger = logger;
    }

    public async Task<FileUploadResult> Handle(UploadProductImageCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує продукт
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new InvalidOperationException($"Продукт з ID {request.ProductId} не знайдено.");
        }

        // Завантажуємо файл
        var fileUrl = await _fileService.SaveFileAsync(
            request.File.OpenReadStream(),
            request.File.FileName,
            request.File.ContentType,
            $"products/{request.ProductId}",
            cancellationToken);

        // Створюємо запис про зображення продукту
        var productImage = new Domain.Entities.ProductImage(
            request.ProductId,
            new Url(fileUrl));

        // Зберігаємо запис про зображення продукту
        await _productImageRepository.AddAsync(productImage, cancellationToken);

        // Повертаємо результат
        return new FileUploadResult
        {
            Id = productImage.Id,
            FileUrl = fileUrl,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType,
            Size = request.File.Length
        };
    }
}
