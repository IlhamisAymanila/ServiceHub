using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Common.Interfaces;

namespace ServiceHub.Infrastructure.Services;

/// <summary>
/// SMTP email service implementation using System.Net.Mail.SmtpClient.
/// Credentials are read exclusively from environment variables / secrets via EmailSettings.
/// </summary>
public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.UseSsl,
            Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword),
            Timeout = 30000,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(to);

        await client.SendMailAsync(message, cancellationToken);
    }
}