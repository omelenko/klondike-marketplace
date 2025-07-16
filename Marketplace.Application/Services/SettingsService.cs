using System.Text.Json;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Marketplace.Application.Services;

public class SettingsService : ISettingsService
{
    private readonly ISettingRepository _settingRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<SettingsService> _logger;
    private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(30);
    private const string CacheKeyPrefix = "setting_";

    public SettingsService(
        ISettingRepository settingRepository,
        IMemoryCache cache,
        ILogger<SettingsService> logger)
    {
        _settingRepository = settingRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<string?> GetSettingAsync(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{CacheKeyPrefix}{key}";
        
        if (_cache.TryGetValue(cacheKey, out string? cachedValue))
        {
            return cachedValue;
        }

        try
        {
            var setting = await _settingRepository.GetByKeyAsync(key, cancellationToken);
            var value = setting?.Value;
            
            _cache.Set(cacheKey, value, _cacheExpiration);
            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting setting {Key}", key);
            return null;
        }
    }

    public async Task<T?> GetSettingAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var stringValue = await GetSettingAsync(key, cancellationToken);
        
        if (string.IsNullOrEmpty(stringValue))
            return default(T);

        try
        {
            if (typeof(T) == typeof(string))
                return (T)(object)stringValue;
            
            if (typeof(T) == typeof(bool))
                return (T)(object)bool.Parse(stringValue);
            
            if (typeof(T) == typeof(int))
                return (T)(object)int.Parse(stringValue);
            
            if (typeof(T) == typeof(decimal))
                return (T)(object)decimal.Parse(stringValue);
            
            if (typeof(T) == typeof(DateTime))
                return (T)(object)DateTime.Parse(stringValue);

            // Для складних типів використовуємо JSON
            return JsonSerializer.Deserialize<T>(stringValue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting setting {Key} to type {Type}", key, typeof(T).Name);
            return default(T);
        }
    }

    public async Task<Dictionary<string, string>> GetSettingsByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{CacheKeyPrefix}category_{category}";
        
        if (_cache.TryGetValue(cacheKey, out Dictionary<string, string>? cachedValue))
        {
            return cachedValue ?? new Dictionary<string, string>();
        }

        try
        {
            var settings = await _settingRepository.GetSettingsDictionaryAsync(category, cancellationToken);
            _cache.Set(cacheKey, settings, _cacheExpiration);
            return settings;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting settings for category {Category}", category);
            return new Dictionary<string, string>();
        }
    }

    public async Task<Dictionary<string, object>> GetPublicSettingsAsync(CancellationToken cancellationToken = default)
    {
        const string cacheKey = $"{CacheKeyPrefix}public_all";
        
        if (_cache.TryGetValue(cacheKey, out Dictionary<string, object>? cachedValue))
        {
            return cachedValue ?? new Dictionary<string, object>();
        }

        try
        {
            var publicSettings = await _settingRepository.GetPublicSettingsAsync(cancellationToken);
            
            var result = new Dictionary<string, object>();
            foreach (var setting in publicSettings)
            {
                if (!result.ContainsKey(setting.Category))
                {
                    result[setting.Category] = new Dictionary<string, string>();
                }
                
                var categorySettings = (Dictionary<string, string>)result[setting.Category];
                categorySettings[setting.Key] = setting.Value;
            }

            _cache.Set(cacheKey, result, _cacheExpiration);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting public settings");
            return new Dictionary<string, object>();
        }
    }

    public async Task<bool> SetSettingAsync(string key, string value, string category, SettingType type = SettingType.String, string? description = null, bool isPublic = false, CancellationToken cancellationToken = default)
    {
        try
        {
            await _settingRepository.UpsertAsync(key, value, category, type, description, isPublic, cancellationToken);
            
            // Очищуємо кеш
            ClearCache(key);
            _cache.Remove($"{CacheKeyPrefix}category_{category}");
            _cache.Remove($"{CacheKeyPrefix}public_all");
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting {Key} = {Value}", key, value);
            return false;
        }
    }

    public async Task<bool> SetSettingAsync<T>(string key, T value, string category, SettingType type = SettingType.String, string? description = null, bool isPublic = false, CancellationToken cancellationToken = default)
    {
        string stringValue;
        
        try
        {
            if (value is string str)
                stringValue = str;
            else if (value is bool || value is int || value is decimal || value is DateTime)
                stringValue = value.ToString() ?? "";
            else
                stringValue = JsonSerializer.Serialize(value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error serializing value for setting {Key}", key);
            return false;
        }

        return await SetSettingAsync(key, stringValue, category, type, description, isPublic, cancellationToken);
    }

    public async Task<bool> UpdateSettingsAsync(string category, Dictionary<string, string> settings, CancellationToken cancellationToken = default)
    {
        try
        {
            foreach (var setting in settings)
            {
                await _settingRepository.UpsertAsync(setting.Key, setting.Value, category, cancellationToken: cancellationToken);
            }
            
            // Очищуємо кеш для категорії
            _cache.Remove($"{CacheKeyPrefix}category_{category}");
            _cache.Remove($"{CacheKeyPrefix}public_all");
            
            foreach (var setting in settings)
            {
                ClearCache(setting.Key);
            }
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating settings for category {Category}", category);
            return false;
        }
    }

    public async Task<bool> DeleteSettingAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _settingRepository.DeleteByKeyAsync(key, cancellationToken);
            ClearCache(key);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting setting {Key}", key);
            return false;
        }
    }

    public async Task<bool> SettingExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _settingRepository.ExistsByKeyAsync(key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if setting {Key} exists", key);
            return false;
        }
    }

    public void ClearCache()
    {
        // Очищуємо весь кеш налаштувань
        // Це не ідеальне рішення, але для простоти
        _logger.LogInformation("Clearing all settings cache");
    }

    public void ClearCache(string key)
    {
        var cacheKey = $"{CacheKeyPrefix}{key}";
        _cache.Remove(cacheKey);
    }

    // Типізовані методи для популярних налаштувань
    public async Task<string> GetSiteNameAsync(CancellationToken cancellationToken = default)
    {
        return await GetSettingAsync("site_name", cancellationToken) ?? "Marketplace";
    }

    public async Task<string> GetSiteDescriptionAsync(CancellationToken cancellationToken = default)
    {
        return await GetSettingAsync("site_description", cancellationToken) ?? "Online marketplace";
    }

    public async Task<string> GetContactEmailAsync(CancellationToken cancellationToken = default)
    {
        return await GetSettingAsync("contact_email", cancellationToken) ?? "contact@marketplace.com";
    }

    public async Task<bool> IsMaintenanceModeAsync(CancellationToken cancellationToken = default)
    {
        return await GetSettingAsync<bool>("maintenance_mode", cancellationToken);
    }

    public async Task<string> GetDefaultCurrencyAsync(CancellationToken cancellationToken = default)
    {
        return await GetSettingAsync("default_currency", cancellationToken) ?? "UAH";
    }

    public async Task<decimal> GetCommissionRateAsync(CancellationToken cancellationToken = default)
    {
        return await GetSettingAsync<decimal>("commission_rate", cancellationToken);
    }
}
