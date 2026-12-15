namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Service for recording audit log entries for security-relevant events.
/// </summary>
public interface IAuditLogService
{
    /// <summary>
    /// Records an audit log entry.
    /// </summary>
    /// <param name="userId">The ID of the user who performed the action (nullable for anonymous events)</param>
    /// <param name="email">The email of the user</param>
    /// <param name="eventType">The type of event (e.g., "Login", "LoginFailed", "PasswordChanged")</param>
    /// <param name="description">Description of the event</param>
    /// <param name="isSuccess">Whether the event was successful</param>
    /// <param name="ipAddress">IP address of the client</param>
    /// <param name="userAgent">User agent of the client</param>
    /// <param name="correlationId">Correlation ID for request tracing</param>
    /// <param name="metadata">Additional metadata as JSON</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task RecordAsync(
        Guid? userId,
        string? email,
        string eventType,
        string description,
        bool isSuccess,
        string? ipAddress = null,
        string? userAgent = null,
        string? correlationId = null,
        string? metadata = null,
        CancellationToken cancellationToken = default);
}