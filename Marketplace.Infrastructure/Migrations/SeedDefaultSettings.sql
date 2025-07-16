-- Seed default settings for the marketplace
-- This script inserts default settings that can be managed through the admin panel

-- Clear existing settings (optional - remove if you want to keep existing settings)
-- DELETE FROM "Settings" WHERE "Category" IN ('general', 'payment', 'email', 'api');

-- General Settings
INSERT INTO "Settings" ("Id", "Key", "Value", "Category", "Type", "Description", "IsPublic", "CreatedAt", "UpdatedAt")
VALUES 
    ('11111111-1111-1111-1111-111111111111', 'site_name', 'Klondike Marketplace', 'general', 0, 'Site name displayed in header and title', true, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111112', 'site_description', 'Your trusted online marketplace for buying and selling products', 'general', 0, 'Site description for SEO and meta tags', true, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111113', 'contact_email', 'contact@klondike.com', 'general', 6, 'Main contact email for customer support', true, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111114', 'maintenance_mode', 'false', 'general', 1, 'Enable maintenance mode to disable site access', false, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111115', 'site_logo', '', 'general', 7, 'URL to site logo image', true, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111116', 'site_favicon', '', 'general', 7, 'URL to site favicon', true, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111117', 'timezone', 'Europe/Kiev', 'general', 0, 'Default timezone for the application', false, NOW(), NULL),
    ('11111111-1111-1111-1111-111111111118', 'date_format', 'DD/MM/YYYY', 'general', 0, 'Default date format', false, NOW(), NULL)
ON CONFLICT ("Key") DO UPDATE SET
    "Value" = EXCLUDED."Value",
    "Description" = EXCLUDED."Description",
    "UpdatedAt" = NOW();

-- Payment Settings
INSERT INTO "Settings" ("Id", "Key", "Value", "Category", "Type", "Description", "IsPublic", "CreatedAt", "UpdatedAt")
VALUES 
    ('22222222-2222-2222-2222-222222222221', 'default_currency', 'UAH', 'payment', 0, 'Default currency for the marketplace', true, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222222', 'commission_rate', '5.0', 'payment', 3, 'Commission rate percentage taken from sellers', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222223', 'stripe_enabled', 'true', 'payment', 1, 'Enable Stripe payment processing', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222224', 'paypal_enabled', 'true', 'payment', 1, 'Enable PayPal payment processing', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222225', 'stripe_public_key', '', 'payment', 8, 'Stripe publishable key', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222226', 'stripe_secret_key', '', 'payment', 8, 'Stripe secret key', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222227', 'paypal_client_id', '', 'payment', 8, 'PayPal client ID', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222228', 'paypal_client_secret', '', 'payment', 8, 'PayPal client secret', false, NOW(), NULL),
    ('22222222-2222-2222-2222-222222222229', 'min_order_amount', '10.0', 'payment', 3, 'Minimum order amount', true, NOW(), NULL),
    ('22222222-2222-2222-2222-22222222222A', 'max_order_amount', '50000.0', 'payment', 3, 'Maximum order amount', true, NOW(), NULL)
ON CONFLICT ("Key") DO UPDATE SET
    "Value" = EXCLUDED."Value",
    "Description" = EXCLUDED."Description",
    "UpdatedAt" = NOW();

-- Email Settings
INSERT INTO "Settings" ("Id", "Key", "Value", "Category", "Type", "Description", "IsPublic", "CreatedAt", "UpdatedAt")
VALUES 
    ('33333333-3333-3333-3333-333333333331', 'from_email', 'noreply@klondike.com', 'email', 6, 'Default from email address', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333332', 'from_name', 'Klondike Marketplace', 'email', 0, 'Default from name for emails', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333333', 'smtp_host', 'smtp.gmail.com', 'email', 0, 'SMTP server hostname', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333334', 'smtp_port', '587', 'email', 2, 'SMTP server port', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333335', 'smtp_username', '', 'email', 0, 'SMTP username', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333336', 'smtp_password', '', 'email', 8, 'SMTP password', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333337', 'smtp_encryption', 'tls', 'email', 0, 'SMTP encryption type (tls/ssl/none)', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333338', 'email_notifications_enabled', 'true', 'email', 1, 'Enable email notifications', false, NOW(), NULL),
    ('33333333-3333-3333-3333-333333333339', 'welcome_email_enabled', 'true', 'email', 1, 'Send welcome email to new users', false, NOW(), NULL),
    ('33333333-3333-3333-3333-33333333333A', 'order_confirmation_enabled', 'true', 'email', 1, 'Send order confirmation emails', false, NOW(), NULL)
ON CONFLICT ("Key") DO UPDATE SET
    "Value" = EXCLUDED."Value",
    "Description" = EXCLUDED."Description",
    "UpdatedAt" = NOW();

-- API Settings
INSERT INTO "Settings" ("Id", "Key", "Value", "Category", "Type", "Description", "IsPublic", "CreatedAt", "UpdatedAt")
VALUES 
    ('44444444-4444-4444-4444-444444444441', 'rate_limit', '60', 'api', 2, 'API rate limit per minute per user', false, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444442', 'enabled', 'true', 'api', 1, 'Enable external API access', false, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444443', 'api_version', 'v1', 'api', 0, 'Current API version', true, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444444', 'max_request_size', '10485760', 'api', 2, 'Maximum request size in bytes (10MB)', false, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444445', 'cors_enabled', 'true', 'api', 1, 'Enable CORS for API requests', false, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444446', 'cors_origins', '*', 'api', 0, 'Allowed CORS origins (comma separated)', false, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444447', 'api_documentation_enabled', 'true', 'api', 1, 'Enable API documentation (Swagger)', false, NOW(), NULL),
    ('44444444-4444-4444-4444-444444444448', 'api_key_required', 'false', 'api', 1, 'Require API key for external access', false, NOW(), NULL)
ON CONFLICT ("Key") DO UPDATE SET
    "Value" = EXCLUDED."Value",
    "Description" = EXCLUDED."Description",
    "UpdatedAt" = NOW();

-- Additional useful settings
INSERT INTO "Settings" ("Id", "Key", "Value", "Category", "Type", "Description", "IsPublic", "CreatedAt", "UpdatedAt")
VALUES 
    ('55555555-5555-5555-5555-555555555551', 'max_upload_size', '5242880', 'general', 2, 'Maximum file upload size in bytes (5MB)', false, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555552', 'allowed_file_types', 'jpg,jpeg,png,gif,pdf,doc,docx', 'general', 0, 'Allowed file types for uploads', false, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555553', 'session_timeout', '1440', 'general', 2, 'Session timeout in minutes', false, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555554', 'enable_registration', 'true', 'general', 1, 'Allow new user registration', true, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555555', 'enable_seller_registration', 'true', 'general', 1, 'Allow seller registration', true, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555556', 'auto_approve_sellers', 'false', 'general', 1, 'Automatically approve seller requests', false, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555557', 'featured_products_limit', '12', 'general', 2, 'Number of featured products to display', true, NOW(), NULL),
    ('55555555-5555-5555-5555-555555555558', 'products_per_page', '20', 'general', 2, 'Default number of products per page', true, NOW(), NULL)
ON CONFLICT ("Key") DO UPDATE SET
    "Value" = EXCLUDED."Value",
    "Description" = EXCLUDED."Description",
    "UpdatedAt" = NOW();
