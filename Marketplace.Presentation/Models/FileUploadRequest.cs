﻿using Microsoft.AspNetCore.Http;

namespace Marketplace.Presentation.Models;

/// <summary>
/// Модель для завантаження файлів
/// </summary>
public class FileUploadRequest
{
    /// <summary>
    /// Файл для завантаження
    /// </summary>
    public IFormFile File { get; set; }
}
