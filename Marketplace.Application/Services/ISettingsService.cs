using Marketplace.Domain.Entities;

namespace Marketplace.Application.Services;

public interface ISettingsService
{
    // Отримання налаштувань
    Task<string?> GetSettingAsync(string key, CancellationToken cancellationToken = default);
    Task<T?> GetSettingAsync<T>(string key, CancellationToken cancellationToken = default);
    Task<Dictionary<string, string>> GetSettingsByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<Dictionary<string, object>> GetPublicSettingsAsync(CancellationToken cancellationToken = default);
    
    // Оновлення налаштувань
    Task<bool> SetSettingAsync(string key, string value, string category, SettingType type = SettingType.String, string? description = null, bool isPublic = false, CancellationToken cancellationToken = default);
    Task<bool> SetSettingAsync<T>(string key, T value, string category, SettingType type = SettingType.String, string? description = null, bool isPublic = false, CancellationToken cancellationToken = default);
    Task<bool> UpdateSettingsAsync(string category, Dictionary<string, string> settings, CancellationToken cancellationToken = default);
    
    // Видалення налаштувань
    Task<bool> DeleteSettingAsync(string key, CancellationToken cancellationToken = default);
    
    // Перевірка існування
    Task<bool> SettingExistsAsync(string key, CancellationToken cancellationToken = default);
    
    // Кешування
    void ClearCache();
    void ClearCache(string key);
    
    // Типізовані методи для популярних налаштувань
    Task<string> GetSiteNameAsync(CancellationToken cancellationToken = default);
    Task<string> GetSiteDescriptionAsync(CancellationToken cancellationToken = default);
    Task<string> GetContactEmailAsync(CancellationToken cancellationToken = default);
    Task<bool> IsMaintenanceModeAsync(CancellationToken cancellationToken = default);
    Task<string> GetDefaultCurrencyAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetCommissionRateAsync(CancellationToken cancellationToken = default);
}
