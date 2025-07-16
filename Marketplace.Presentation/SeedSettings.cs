using Marketplace.Domain.Entities;
using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Presentation;

public static class SeedSettings
{
    public static async Task SeedDefaultSettingsAsync(MarketplaceDbContext context)
    {
        // Check if settings already exist
        var existingSettings = await context.Settings.AnyAsync();
        if (existingSettings)
        {
            Console.WriteLine("Settings already exist. Skipping seed.");
            return;
        }

        var settings = new List<Setting>
        {
            // General Settings
            new Setting("site_name", "Klondike Marketplace", "general", SettingType.String, "Site name displayed in header and title", true),
            new Setting("site_description", "Your trusted online marketplace for buying and selling products", "general", SettingType.String, "Site description for SEO and meta tags", true),
            new Setting("contact_email", "contact@klondike.com", "general", SettingType.Email, "Main contact email for customer support", true),
            new Setting("maintenance_mode", "false", "general", SettingType.Boolean, "Enable maintenance mode to disable site access", false),
            new Setting("timezone", "Europe/Kiev", "general", SettingType.String, "Default timezone for the application", false),
            new Setting("date_format", "DD/MM/YYYY", "general", SettingType.String, "Default date format", false),
            new Setting("max_upload_size", "5242880", "general", SettingType.Integer, "Maximum file upload size in bytes (5MB)", false),
            new Setting("enable_registration", "true", "general", SettingType.Boolean, "Allow new user registration", true),
            new Setting("enable_seller_registration", "true", "general", SettingType.Boolean, "Allow seller registration", true),
            new Setting("products_per_page", "20", "general", SettingType.Integer, "Default number of products per page", true),

            // Payment Settings
            new Setting("default_currency", "UAH", "payment", SettingType.String, "Default currency for the marketplace", true),
            new Setting("commission_rate", "5.0", "payment", SettingType.Decimal, "Commission rate percentage taken from sellers", false),
            new Setting("stripe_enabled", "true", "payment", SettingType.Boolean, "Enable Stripe payment processing", false),
            new Setting("paypal_enabled", "true", "payment", SettingType.Boolean, "Enable PayPal payment processing", false),
            new Setting("min_order_amount", "10.0", "payment", SettingType.Decimal, "Minimum order amount", true),
            new Setting("max_order_amount", "50000.0", "payment", SettingType.Decimal, "Maximum order amount", true),

            // Email Settings
            new Setting("from_email", "noreply@klondike.com", "email", SettingType.Email, "Default from email address", false),
            new Setting("from_name", "Klondike Marketplace", "email", SettingType.String, "Default from name for emails", false),
            new Setting("smtp_host", "smtp.gmail.com", "email", SettingType.String, "SMTP server hostname", false),
            new Setting("smtp_port", "587", "email", SettingType.Integer, "SMTP server port", false),
            new Setting("smtp_encryption", "tls", "email", SettingType.String, "SMTP encryption type (tls/ssl/none)", false),
            new Setting("email_notifications_enabled", "true", "email", SettingType.Boolean, "Enable email notifications", false),
            new Setting("welcome_email_enabled", "true", "email", SettingType.Boolean, "Send welcome email to new users", false),
            new Setting("order_confirmation_enabled", "true", "email", SettingType.Boolean, "Send order confirmation emails", false),

            // API Settings
            new Setting("rate_limit", "60", "api", SettingType.Integer, "API rate limit per minute per user", false),
            new Setting("enabled", "true", "api", SettingType.Boolean, "Enable external API access", false),
            new Setting("api_version", "v1", "api", SettingType.String, "Current API version", true),
            new Setting("cors_enabled", "true", "api", SettingType.Boolean, "Enable CORS for API requests", false),
            new Setting("api_documentation_enabled", "true", "api", SettingType.Boolean, "Enable API documentation (Swagger)", false),
            new Setting("api_key_required", "false", "api", SettingType.Boolean, "Require API key for external access", false)
        };

        await context.Settings.AddRangeAsync(settings);
        await context.SaveChangesAsync();

        Console.WriteLine($"Successfully seeded {settings.Count} default settings.");
    }
}
