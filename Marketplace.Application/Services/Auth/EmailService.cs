using Microsoft.Extensions.Configuration;
using MimeKit;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Services.Auth;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ISettingRepository _settingRepository;

    public EmailService(IConfiguration configuration, ISettingRepository settingRepository)
    {
        _configuration = configuration;
        _settingRepository = settingRepository;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken)
    {
        try
        {
            // Try to get settings from database first, fallback to configuration
            var smtpHost = await GetSettingValueAsync("smtp_host", cancellationToken)
                ?? _configuration["Email:SmtpHost"]
                ?? throw new InvalidOperationException("SMTP Host is not configured.");

            var smtpPortStr = await GetSettingValueAsync("smtp_port", cancellationToken)
                ?? _configuration["Email:SmtpPort"];
            var smtpPort = int.TryParse(smtpPortStr, out var port)
                ? port
                : throw new InvalidOperationException("SMTP Port is not configured.");

            var smtpUsername = _configuration["Email:SmtpUsername"]
                ?? throw new InvalidOperationException("SMTP Username is not configured.");
            var smtpPassword = _configuration["Email:SmtpPassword"]
                ?? throw new InvalidOperationException("SMTP Password is not configured.");

            var senderEmail = await GetSettingValueAsync("from_email", cancellationToken)
                ?? _configuration["Email:SenderEmail"]
                ?? throw new InvalidOperationException("Sender Email is not configured.");

            var senderName = await GetSettingValueAsync("from_name", cancellationToken)
                ?? _configuration["Email:SenderName"]
                ?? "Klondike Marketplace";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(smtpHost, smtpPort, MailKit.Security.SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(smtpUsername, smtpPassword, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to send email: {ex.Message}", ex);
        }
    }

    private async Task<string?> GetSettingValueAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            var setting = await _settingRepository.GetByKeyAsync(key, cancellationToken);
            return setting?.Value;
        }
        catch
        {
            // If database is not available or setting doesn't exist, return null
            return null;
        }
    }
}
