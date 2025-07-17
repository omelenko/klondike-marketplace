using Marketplace.Application.Commands.Setting;
using Marketplace.Application.Queries.Setting;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/settings")]
[Authorize(Roles = "Admin")] // Тільки адміністратори
public class AdminSettingsController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminSettingsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpGet("general")]
    public async Task<IActionResult> GetGeneralSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("general");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("general")]
    public async Task<IActionResult> UpdateGeneralSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("general", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("General settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update general settings"));
    }

    [HttpGet("payment")]
    public async Task<IActionResult> GetPaymentSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("payment");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("payment")]
    public async Task<IActionResult> UpdatePaymentSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("payment", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Payment settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update payment settings"));
    }

    [HttpGet("shipping")]
    public async Task<IActionResult> GetShippingSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("shipping");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("shipping")]
    public async Task<IActionResult> UpdateShippingSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("shipping", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Shipping settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update shipping settings"));
    }

    [HttpGet("email")]
    public async Task<IActionResult> GetEmailSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("email");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("email")]
    public async Task<IActionResult> UpdateEmailSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("email", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Email settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update email settings"));
    }

    [HttpGet("api")]
    public async Task<IActionResult> GetApiSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("api");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("api")]
    public async Task<IActionResult> UpdateApiSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("api", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("API settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update API settings"));
    }



    [HttpPost("validate")]
    public async Task<IActionResult> ValidateSettings(
        [FromBody] ValidateSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResults = new List<object>();

        foreach (var setting in request.Settings)
        {
            var isValid = ValidateSetting(setting.Key, setting.Value);
            validationResults.Add(new
            {
                key = setting.Key,
                value = setting.Value,
                isValid = isValid.IsValid,
                errors = isValid.Errors
            });
        }

        return Ok(ApiResponse<object>.SuccessWithData(new { validationResults }));
    }

    [HttpPost("backup")]
    public async Task<IActionResult> BackupSettings(CancellationToken cancellationToken = default)
    {
        try
        {
            var categories = new[] { "general", "email", "payment", "api" };
            var backup = new Dictionary<string, Dictionary<string, string>>();

            foreach (var category in categories)
            {
                var query = new GetSettingsByCategoryQuery(category);
                var settings = await _mediator.Send(query, cancellationToken);
                backup[category] = settings;
            }

            var backupData = new
            {
                timestamp = DateTime.UtcNow,
                version = "1.0",
                settings = backup
            };

            return Ok(ApiResponse<object>.SuccessWithData(backupData, "Settings backup created successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object>.Failure($"Failed to create backup: {ex.Message}"));
        }
    }

    [HttpPost("seed")]
    public async Task<IActionResult> SeedDefaultSettings(CancellationToken cancellationToken = default)
    {
        try
        {
            var defaultSettings = new Dictionary<string, Dictionary<string, string>>
            {
                ["general"] = new()
                {
                    ["site_name"] = "Klondike Marketplace",
                    ["site_description"] = "Your trusted online marketplace for buying and selling products",
                    ["contact_email"] = "contact@klondike.com",
                    ["maintenance_mode"] = "false",
                    ["timezone"] = "Europe/Kiev",
                    ["date_format"] = "DD/MM/YYYY",
                    ["enable_registration"] = "true",
                    ["enable_seller_registration"] = "true",
                    ["products_per_page"] = "20"
                },
                ["payment"] = new()
                {
                    ["default_currency"] = "UAH",
                    ["commission_rate"] = "5.0",
                    ["stripe_enabled"] = "true",
                    ["paypal_enabled"] = "true",
                    ["min_order_amount"] = "10.0",
                    ["max_order_amount"] = "50000.0"
                },
                ["email"] = new()
                {
                    ["from_email"] = "noreply@klondike.com",
                    ["from_name"] = "Klondike Marketplace",
                    ["smtp_host"] = "smtp.gmail.com",
                    ["smtp_port"] = "587",
                    ["smtp_encryption"] = "tls",
                    ["email_notifications_enabled"] = "true",
                    ["welcome_email_enabled"] = "true",
                    ["order_confirmation_enabled"] = "true"
                },
                ["api"] = new()
                {
                    ["rate_limit"] = "60",
                    ["enabled"] = "true",
                    ["api_version"] = "v1",
                    ["cors_enabled"] = "true",
                    ["api_documentation_enabled"] = "true",
                    ["api_key_required"] = "false"
                }
            };

            foreach (var category in defaultSettings)
            {
                var command = new UpdateSettingsCommand(category.Key, category.Value);
                await _mediator.Send(command, cancellationToken);
            }

            return Ok(ApiResponse.SuccessResponse("Default settings seeded successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Failed to seed settings: {ex.Message}"));
        }
    }

    private (bool IsValid, List<string> Errors) ValidateSetting(string key, string value)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add("Value cannot be empty");
        }

        switch (key.ToLower())
        {
            case "site_name":
                if (value.Length > 100)
                    errors.Add("Site name cannot exceed 100 characters");
                break;
            case "admin_email":
            case "smtp_username":
                if (!IsValidEmail(value))
                    errors.Add("Invalid email format");
                break;
            case "smtp_port":
                if (!int.TryParse(value, out var port) || port < 1 || port > 65535)
                    errors.Add("Invalid port number");
                break;
        }

        return (errors.Count == 0, errors);
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}

// Request DTOs
public class ValidateSettingsRequest
{
    public Dictionary<string, string> Settings { get; set; } = new();
}
