﻿namespace Marketplace.Application.Responses;

/// <summary>
/// Результат завантаження файлу
/// </summary>
public class FileUploadResult
{
    /// <summary>
    /// Ідентифікатор завантаженого файлу
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// URL для доступу до файлу
    /// </summary>
    public string FileUrl { get; set; }

    /// <summary>
    /// Ім'я файлу
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// MIME-тип файлу
    /// </summary>
    public string ContentType { get; set; }

    /// <summary>
    /// Розмір файлу в байтах
    /// </summary>
    public long Size { get; set; }

    public FileUploadResult() { }

    public FileUploadResult(Guid id)
    {
        Id = id;
    }
}
