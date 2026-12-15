using Microsoft.EntityFrameworkCore;
using ServiceHub.Application.Common.Interfaces;
using ServiceHub.Domain.Entities;
using ServiceHub.Infrastructure.Data;

namespace ServiceHub.Infrastructure.Services;

/// <summary>
/// Audit log service implementation that records security-relevant events to the database.
/// </summary>
public class AuditLogService : IAuditLogService
{
    private readonly ServiceHubDbContext _dbContext;

    public AuditLogService(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task RecordAsync(
        Guid? userId,
        string? email,
        string eventType,
        string description,
        bool isSuccess,
        string? ipAddress = null,
        string? userAgent = null,
        string? correlationId = null,
        string? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new AuditLogEntry
        {
            UserId = userId,
            Email = email,
            EventType = eventType,
            Description = description,
            IsSuccess = isSuccess,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            CorrelationId = correlationId,
            Metadata = metadata,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.AuditLogEntries.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}