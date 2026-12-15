using ServiceHub.Domain.Common;

namespace ServiceHub.Domain.Entities;

/// <summary>
/// Audit log entry for security-relevant events.
/// Records who performed what action, when, and the outcome.
/// </summary>
public class AuditLogEntry : BaseEntity
{
    /// <summary>
    /// The user who performed the action (nullable for anonymous events)
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// The email of the user (captured for anonymous events too)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// The type of event (e.g., "Login", "LoginFailed", "PasswordChanged", "Logout", "AccountDeactivated", "Registered")
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Description of the event
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Whether the event was successful
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// IP address of the client (if available)
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent of the client (if available)
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Correlation ID for request tracing
    /// </summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Additional metadata as JSON (e.g., roles, old/new values)
    /// </summary>
    public string? Metadata { get; set; }
}