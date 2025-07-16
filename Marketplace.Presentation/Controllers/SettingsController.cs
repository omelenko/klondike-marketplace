using Marketplace.Application.Commands.Setting;
using Marketplace.Application.Queries.Setting;
using Marketplace.Application.Services.Auth;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SettingTypeEnum = Marketplace.Domain.Enums.SettingType;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/settings")]
public class SettingsController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly ISettingRepository _settingRepository;
    private readonly IEmailService _emailService;

    public SettingsController(IMediator mediator, ISettingRepository settingRepository, IEmailService emailService)
    {
        _mediator = mediator;
        _settingRepository = settingRepository;
        _emailService = emailService;
    }

    /// <summary>
    /// Отримати публічні налаштування (без авторизації)
    /// </summary>
    [HttpGet("public")]
    public async Task<IActionResult> GetPublicSettings(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetPublicSettingsQuery();
            var settings = await _mediator.Send(query, cancellationToken);

            return Ok(ApiResponse<Dictionary<string, object>>.SuccessWithData(settings));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to get public settings: {ex.Message}"));
        }
    }

    /// <summary>
    /// Отримати налаштування за категорією (публічні)
    /// </summary>
    [HttpGet("public/{category}")]
    public async Task<IActionResult> GetPublicSettingsByCategory(string category, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetPublicSettingsByCategoryQuery(category);
            var settings = await _mediator.Send(query, cancellationToken);

            return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to get public settings for category {category}: {ex.Message}"));
        }
    }

    /// <summary>
    /// Тимчасовий endpoint для тестування (без авторизації) - ВИДАЛИТИ В ПРОДАКШЕНІ!
    /// </summary>
    [HttpGet("test/general")]
    public async Task<IActionResult> GetGeneralSettingsTest(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetSettingsByCategoryQuery("general");
            var settings = await _mediator.Send(query, cancellationToken);

            return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to get general settings: {ex.Message}"));
        }
    }

    /// <summary>
    /// Тимчасовий endpoint для оновлення публічності налаштувань (без авторизації) - ВИДАЛИТИ В ПРОДАКШЕНІ!
    /// </summary>
    [HttpPost("test/update-public")]
    public async Task<IActionResult> UpdatePublicSettingsTest(CancellationToken cancellationToken)
    {
        try
        {
            // Список налаштувань, які повинні бути публічними
            var publicSettingsKeys = new[]
            {
                "site_name", "site_description", "contact_email", "date_format",
                "enable_registration", "enable_seller_registration", "products_per_page",
                "default_currency", "min_order_amount", "max_order_amount",
                "enabled", "api_version", "api_documentation_enabled"
            };

            foreach (var key in publicSettingsKeys)
            {
                var setting = await _settingRepository.GetByKeyAsync(key, cancellationToken);
                if (setting != null)
                {
                    setting.Update(isPublic: true);
                    await _settingRepository.UpdateAsync(setting, cancellationToken);
                }
            }

            return Ok(ApiResponse.SuccessResponse("Public settings updated successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to update public settings: {ex.Message}"));
        }
    }

    /// <summary>
    /// Тимчасовий endpoint для оновлення конкретного налаштування (без авторизації) - ВИДАЛИТИ В ПРОДАКШЕНІ!
    /// </summary>
    [HttpPost("test/update/{key}")]
    public async Task<IActionResult> UpdateSettingTest(string key, [FromBody] string value, CancellationToken cancellationToken)
    {
        try
        {
            var setting = await _settingRepository.GetByKeyAsync(key, cancellationToken);
            if (setting == null)
            {
                return NotFound(ApiResponse.Failure($"Setting with key '{key}' not found."));
            }

            setting.Update(value: value);
            await _settingRepository.UpdateAsync(setting, cancellationToken);

            return Ok(ApiResponse.SuccessResponse($"Setting '{key}' updated successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to update setting: {ex.Message}"));
        }
    }

    /// <summary>
    /// Тимчасовий endpoint для тестування email (без авторизації) - ВИДАЛИТИ В ПРОДАКШЕНІ!
    /// </summary>
    [HttpPost("test/email")]
    public async Task<IActionResult> TestEmailTest([FromBody] TestEmailRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _emailService.SendEmailAsync(
                request.Email,
                "Тестовий email з Klondike Marketplace",
                "<h1>Тестовий email</h1><p>Це тестовий email для перевірки налаштувань SMTP.</p>",
                cancellationToken);

            return Ok(ApiResponse.SuccessResponse("Email sent successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to send email: {ex.Message}"));
        }
    }

    /// <summary>
    /// Отримати всі налаштування для адмін панелі (з авторизацією)
    /// </summary>
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllSettingsForAdmin(CancellationToken cancellationToken)
    {
        try
        {
            var allSettings = await _settingRepository.GetAllAsync();
            var groupedSettings = allSettings
                .GroupBy(s => s.Category)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(s => s.Key, s => new
                    {
                        value = s.Value,
                        type = s.Type.ToString(),
                        description = s.Description,
                        isPublic = s.IsPublic,
                        updatedAt = s.UpdatedAt
                    })
                );

            return Ok(ApiResponse<object>.SuccessWithData(groupedSettings, "Settings retrieved successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to get settings: {ex.Message}"));
        }
    }

    /// <summary>
    /// Отримати налаштування за категорією для адмін панелі
    /// </summary>
    [HttpGet("admin/{category}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSettingsByCategoryForAdmin(string category, CancellationToken cancellationToken)
    {
        try
        {
            var settings = await _settingRepository.GetByCategoryAsync(category, cancellationToken);
            var settingsDict = settings.ToDictionary(s => s.Key, s => new
            {
                value = s.Value,
                type = s.Type.ToString(),
                description = s.Description,
                isPublic = s.IsPublic,
                updatedAt = s.UpdatedAt
            });

            return Ok(ApiResponse<object>.SuccessWithData(settingsDict, "Settings retrieved successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to get settings for category {category}: {ex.Message}"));
        }
    }

    /// <summary>
    /// Оновити налаштування за категорією
    /// </summary>
    [HttpPut("admin/{category}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateSettingsByCategory(string category, [FromBody] Dictionary<string, object> settings, CancellationToken cancellationToken)
    {
        try
        {
            var command = new UpdateSettingsCommand(
                category,
                settings.ToDictionary(kvp => kvp.Key, kvp => kvp.Value?.ToString() ?? "")
            );

            var result = await _mediator.Send(command, cancellationToken);

            if (result)
            {
                return Ok(ApiResponse.SuccessResponse("Settings updated successfully."));
            }
            else
            {
                return BadRequest(ApiResponse.Failure("Failed to update settings."));
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to update settings: {ex.Message}"));
        }
    }

    /// <summary>
    /// Створити або оновити окреме налаштування
    /// </summary>
    [HttpPut("admin/{category}/{key}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateSingleSetting(string category, string key, [FromBody] UpdateSingleSettingRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var settingType = DetermineSettingType(key, request.Value);

            await _settingRepository.UpsertAsync(
                key,
                request.Value,
                category,
                (SettingType)settingType,
                request.Description,
                request.IsPublic,
                cancellationToken);

            return Ok(ApiResponse.SuccessResponse("Setting updated successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to update setting: {ex.Message}"));
        }
    }

    /// <summary>
    /// Видалити налаштування
    /// </summary>
    [HttpDelete("admin/{category}/{key}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSetting(string category, string key, CancellationToken cancellationToken)
    {
        try
        {
            var setting = await _settingRepository.GetByKeyAsync(key, cancellationToken);
            if (setting == null)
            {
                return NotFound(ApiResponse.Failure("Setting not found."));
            }

            await _settingRepository.DeleteAsync(setting.Id, cancellationToken);
            return Ok(ApiResponse.SuccessResponse("Setting deleted successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to delete setting: {ex.Message}"));
        }
    }

    /// <summary>
    /// Тимчасовий endpoint для створення налаштувань (без авторизації) - ВИДАЛИТИ В ПРОДАКШЕНІ!
    /// </summary>
    [HttpPost("test/seed")]
    public async Task<IActionResult> SeedDefaultSettingsTest(CancellationToken cancellationToken)
    {
        try
        {
            // Створюємо налаштування з правильними типами та публічністю
            var settingsToCreate = new List<(string key, string value, string category, SettingType type, string description, bool isPublic)>
            {
                // General Settings (деякі публічні)
                ("site_name", "Klondike Marketplace", "general", SettingType.String, "Site name displayed in header", true),
                ("site_description", "Your trusted online marketplace for buying and selling products", "general", SettingType.String, "Site description for SEO", true),
                ("contact_email", "contact@klondike.com", "general", SettingType.Email, "Main contact email", true),
                ("maintenance_mode", "false", "general", SettingType.Boolean, "Enable maintenance mode", false),
                ("timezone", "Europe/Kiev", "general", SettingType.String, "Default timezone", false),
                ("date_format", "DD/MM/YYYY", "general", SettingType.String, "Default date format", true),
                ("enable_registration", "true", "general", SettingType.Boolean, "Allow new user registration", true),
                ("enable_seller_registration", "true", "general", SettingType.Boolean, "Allow seller registration", true),
                ("products_per_page", "20", "general", SettingType.Integer, "Products per page", true),
                // Payment Settings (деякі публічні)
                ("default_currency", "UAH", "payment", SettingType.String, "Default currency", true),
                ("commission_rate", "5.0", "payment", SettingType.Decimal, "Commission rate percentage", false),
                ("stripe_enabled", "true", "payment", SettingType.Boolean, "Enable Stripe payments", false),
                ("paypal_enabled", "true", "payment", SettingType.Boolean, "Enable PayPal payments", false),
                ("min_order_amount", "10.0", "payment", SettingType.Decimal, "Minimum order amount", true),
                ("max_order_amount", "50000.0", "payment", SettingType.Decimal, "Maximum order amount", true),

                // Email Settings (приватні)
                ("from_email", "noreply@klondike.com", "email", SettingType.Email, "From email address", false),
                ("from_name", "Klondike Marketplace", "email", SettingType.String, "From name", false),
                ("smtp_host", "smtp.gmail.com", "email", SettingType.String, "SMTP host", false),
                ("smtp_port", "587", "email", SettingType.Integer, "SMTP port", false),
                ("smtp_encryption", "tls", "email", SettingType.String, "SMTP encryption", false),
                ("email_notifications_enabled", "true", "email", SettingType.Boolean, "Enable email notifications", false),
                ("welcome_email_enabled", "true", "email", SettingType.Boolean, "Enable welcome emails", false),
                ("order_confirmation_enabled", "true", "email", SettingType.Boolean, "Enable order confirmation emails", false),

                // API Settings (деякі публічні)
                ("rate_limit", "60", "api", SettingType.Integer, "API rate limit per minute", false),
                ("enabled", "true", "api", SettingType.Boolean, "Enable API access", true),
                ("api_version", "v1", "api", SettingType.String, "Current API version", true),
                ("cors_enabled", "true", "api", SettingType.Boolean, "Enable CORS", false),
                ("api_documentation_enabled", "true", "api", SettingType.Boolean, "Enable API documentation", true),
                ("api_key_required", "false", "api", SettingType.Boolean, "Require API key", false)
            };

            foreach (var setting in settingsToCreate)
            {
                await _settingRepository.UpsertAsync(
                    setting.key,
                    setting.value,
                    setting.category,
                    setting.type,
                    setting.description,
                    setting.isPublic,
                    cancellationToken);
            }

            return Ok(ApiResponse.SuccessResponse("Default settings seeded successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to seed settings: {ex.Message}"));
        }
    }

    private static SettingTypeEnum DetermineSettingType(string key, string value)
    {
        // Спробуємо визначити тип на основі ключа та значення
        if (key.Contains("enable") || key.Contains("enabled") || key.Contains("maintenance"))
        {
            return SettingTypeEnum.Boolean;
        }

        if (key.Contains("port") || key.Contains("limit") || key.Contains("per_page"))
        {
            return SettingTypeEnum.Integer;
        }

        if (key.Contains("amount") || key.Contains("rate") || key.Contains("commission"))
        {
            return SettingTypeEnum.Decimal;
        }

        if (bool.TryParse(value, out _))
        {
            return SettingTypeEnum.Boolean;
        }

        if (int.TryParse(value, out _))
        {
            return SettingTypeEnum.Integer;
        }

        if (decimal.TryParse(value, out _))
        {
            return SettingTypeEnum.Decimal;
        }

        return SettingTypeEnum.String;
    }
}

public class TestEmailRequest
{
    public string Email { get; set; } = string.Empty;
}

public class UpdateSingleSettingRequest
{
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublic { get; set; } = false;
}
