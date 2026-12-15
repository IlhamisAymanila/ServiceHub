namespace ServiceHub.Application.Common.DTOs;

/// <summary>
/// Strongly typed email settings with validation.
/// </summary>
public class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string SmtpUser { get; set; } = string.Empty;
    public string SmtpPassword { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "ServiceHub";
    public bool UseSsl { get; set; } = true;

    /// <summary>
    /// Validates that required email settings are configured.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(SmtpHost))
            throw new InvalidOperationException("EmailSettings: SmtpHost must be configured.");
        if (SmtpPort <= 0 || SmtpPort > 65535)
            throw new InvalidOperationException("EmailSettings: SmtpPort must be a valid port number.");
        if (string.IsNullOrWhiteSpace(SmtpUser))
            throw new InvalidOperationException("EmailSettings: SmtpUser must be configured.");
        if (string.IsNullOrWhiteSpace(SmtpPassword))
            throw new InvalidOperationException("EmailSettings: SmtpPassword must be configured.");
        if (string.IsNullOrWhiteSpace(FromEmail))
            throw new InvalidOperationException("EmailSettings: FromEmail must be configured.");
    }
}