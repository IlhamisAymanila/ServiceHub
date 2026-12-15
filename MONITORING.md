# Monitoring & Alerting

This document describes the monitoring, logging, and alerting approach for ServiceHub in production.

## Logging

### Structured Logging

ServiceHub uses **Serilog** for structured logging with the following configuration:

- **Console sink**: Logs to stdout (captured by container orchestration)
- **File sink**: Rolling daily logs to `logs/servicehub-.log` with 30-day retention
- **Minimum level**: `Information` for application logs, `Warning` for Microsoft/EF Core/ASP.NET Core
- **Log enrichment**: Correlation ID (`X-Correlation-ID`) is added to every log entry for request tracing

### Log Format

Console output template:
```
[{Timestamp:HH:mm:ss} {Level:u3}] {CorrelationId} {SourceContext} {Message:lj}
```

File output template:
```
{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {CorrelationId} {SourceContext} {Message:lj}
```

### Sensitive Data Masking

The following data is **never** logged:
- Passwords or password hashes
- JWT tokens or security stamps
- Connection strings containing credentials
- Email SMTP credentials
- Personal data beyond what is necessary for auditing (user email is logged for audit events only)

All log output uses structured properties rather than string interpolation to prevent accidental sensitive data leakage.

### Correlation IDs

Every HTTP request is assigned a correlation ID:
1. Client provides `X-Correlation-ID` header, OR
2. Server generates a new GUID

The correlation ID is:
- Added to the response as `X-Correlation-ID` header
- Enriched in all Serilog log entries for that request
- Stored in audit log entries for traceability

## Audit Logging

Security-relevant events are audited to the `AuditLogEntries` table in the database. Each audit record captures:

| Field | Description |
|-------|-------------|
| `UserId` | ID of the user (nullable for anonymous events) |
| `Email` | User email (captured even for anonymous events) |
| `EventType` | Type of event (Login, LoginFailed, PasswordChanged, Logout, AccountDeactivated, Registered, DeactivationFailed, PasswordChangeFailed) |
| `Description` | Human-readable description |
| `IsSuccess` | Whether the event succeeded |
| `IpAddress` | Client IP address |
| `UserAgent` | Client user agent |
| `CorrelationId` | Request correlation ID for tracing |
| `Metadata` | Additional JSON metadata (e.g., role) |
| `CreatedAt` | Timestamp of the event |

### Audited Events

| Event | Triggered When |
|-------|---------------|
| `Registered` | New user registration |
| `Login` | Successful login |
| `LoginFailed` | Failed login (user not found, locked, inactive, wrong password) |
| `PasswordChanged` | Successful password change |
| `PasswordChangeFailed` | Failed password change (wrong current password) |
| `Logout` | Successful logout |
| `AccountDeactivated` | Successful account deactivation |
| `DeactivationFailed` | Failed deactivation (already inactive, wrong password) |

## Health Endpoints

### `/health`

Returns the application health status. Available in all environments.

```bash
GET /health
```

Response: `200 OK` when healthy.

### Docker Health Check

The SQL Server container includes a health check:
```bash
/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P ${SA_PASSWORD} -Q 'SELECT 1'
```

## Metrics

ServiceHub does not currently expose Prometheus metrics. The `/health` endpoint can be used by load balancers and orchestrators for liveness/readiness probes.

## Log Retention

| Log Type | Retention |
|----------|-----------|
| Application logs (file) | 30 days |
| Audit log entries (database) | Indefinite (configured by DBA) |
| Container stdout/stderr | Orchestrator-dependent |

## Alerting

Recommended alerts for production monitoring:

| Alert | Condition | Severity |
|-------|-----------|----------|
| API Down | `/health` returns non-200 for 2 consecutive checks | Critical |
| High Login Failure Rate | > 10 `LoginFailed` events per minute | Warning |
| Account Lockout | User account locked due to failed attempts | Info |
| Database Connection Failure | EF Core cannot connect to SQL Server | Critical |
| Disk Space | Log disk > 85% full | Warning |

## Log Aggregation

For production deployments, forward logs to a centralized logging system (e.g., ELK stack, Splunk, Azure Monitor, AWS CloudWatch) using the file sink or stdout capture.

Example Docker logging driver configuration:
```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```