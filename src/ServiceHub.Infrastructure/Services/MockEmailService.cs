using System.Collections.Concurrent;
using ServiceHub.Application.Common.Interfaces;

namespace ServiceHub.Infrastructure.Services;

/// <summary>
/// Mock email service for development and testing.
/// Writes emails to an in-memory collection instead of sending them.
/// MUST NOT be registered in production.
/// </summary>
public class MockEmailService : IEmailService
{
    private readonly ConcurrentQueue<EmailMessage> _sentEmails = new();

    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        _sentEmails.Enqueue(new EmailMessage(to, subject, htmlBody, DateTime.UtcNow));
        return Task.CompletedTask;
    }

    /// <summary>
    /// Gets all emails sent through this mock service (for testing).
    /// </summary>
    public IReadOnlyList<EmailMessage> GetSentEmails() => _sentEmails.ToArray();

    /// <summary>
    /// Clears all sent emails (for test cleanup).
    /// </summary>
    public void Clear() { while (_sentEmails.TryDequeue(out _)) { } }

    public record EmailMessage(string To, string Subject, string HtmlBody, DateTime SentAt);
}