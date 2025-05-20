using Microsoft.AspNetCore.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Services.Interfaces;

/// <summary>
/// Інтерфейс для роботи з файловою системою
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Зберігає файл у файловій системі
    /// </summary>
    /// <param name="file">Файл для збереження</param>
    /// <param name="folderPath">Шлях до папки відносно кореневої папки</param>
    /// <param name="fileName">Ім'я файлу (якщо не вказано, буде згенеровано унікальне ім'я)</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>URL-шлях до збереженого файлу</returns>
    Task<string> SaveFileAsync(IFormFile file, string folderPath, string? fileName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Видаляє файл з файлової системи
    /// </summary>
    /// <param name="filePath">Шлях до файлу відносно кореневої папки</param>
    /// <returns>true, якщо файл успішно видалено, інакше false</returns>
    bool DeleteFile(string filePath);

    /// <summary>
    /// Перевіряє, чи існує файл
    /// </summary>
    /// <param name="filePath">Шлях до файлу відносно кореневої папки</param>
    /// <returns>true, якщо файл існує, інакше false</returns>
    bool FileExists(string filePath);

    /// <summary>
    /// Отримує повний шлях до файлу
    /// </summary>
    /// <param name="relativePath">Відносний шлях до файлу</param>
    /// <returns>Повний шлях до файлу</returns>
    string GetFullPath(string relativePath);
}
