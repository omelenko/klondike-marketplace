using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Marketplace.Application.Services.Auth;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken)
    {
        try
        {
            var smtpHost = _configuration["Email:SmtpHost"]
                ?? throw new InvalidOperationException("SMTP Host is not configured.");
            var smtpPort = int.TryParse(_configuration["Email:SmtpPort"], out var port)
                ? port
                : throw new InvalidOperationException("SMTP Port is not configured.");
            var smtpUsername = _configuration["Email:SmtpUsername"]
                ?? throw new InvalidOperationException("SMTP Username is not configured.");
            var smtpPassword = _configuration["Email:SmtpPassword"]
                ?? throw new InvalidOperationException("SMTP Password is not configured.");
            var senderEmail = _configuration["Email:SenderEmail"]
                ?? throw new InvalidOperationException("Sender Email is not configured.");
            var senderName = _configuration["Email:SenderName"] ?? "Cineflow";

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
}
