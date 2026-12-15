# Backup & Restore Procedures

This document describes the backup and restore procedures for the ServiceHub production database (SQL Server 2022).

## Overview

ServiceHub uses SQL Server 2022 as its primary database. The database contains user accounts, services, bookings, availability schedules, and password reset tokens. Regular backups are essential for disaster recovery.

## Database Backup

### Full Database Backup

Create a full backup of the `ServiceHub` database:

```bash
# Using sqlcmd (inside the sqlserver container)
docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "BACKUP DATABASE [ServiceHub] TO DISK = N'/var/opt/mssql/backups/ServiceHub_Full_$(date +%Y%m%d_%H%M%S).bak' WITH INIT, COMPRESSION"

# Or from the host using docker cp
docker exec servicehub-sqlserver mkdir -p /var/opt/mssql/backups
docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "BACKUP DATABASE [ServiceHub] TO DISK = N'/var/opt/mssql/backups/ServiceHub_Full.bak' WITH INIT, COMPRESSION"
docker cp servicehub-sqlserver:/var/opt/mssql/backups/ServiceHub_Full.bak ./backups/
```

### Automated Backup Schedule

A recommended cron job for daily backups at 02:00 UTC:

```cron
0 2 * * * /usr/local/bin/servicehub-backup.sh >> /var/log/servicehub-backup.log 2>&1
```

Example `/usr/local/bin/servicehub-backup.sh`:

```bash
#!/bin/bash
set -euo pipefail

BACKUP_DIR="/backups/servicehub"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
BACKUP_FILE="ServiceHub_Full_${TIMESTAMP}.bak"
SA_PASSWORD="${SA_PASSWORD:?SA_PASSWORD must be set}"

mkdir -p "$BACKUP_DIR"

docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -C -S localhost -U sa -P "$SA_PASSWORD" \
  -Q "BACKUP DATABASE [ServiceHub] TO DISK = N'/var/opt/mssql/backups/${BACKUP_FILE}' WITH INIT, COMPRESSION"

docker cp servicehub-sqlserver:/var/opt/mssql/backups/${BACKUP_FILE} "${BACKUP_DIR}/"

# Retain only the last 7 daily backups
find "$BACKUP_DIR" -name "ServiceHub_Full_*.bak" -mtime +7 -delete

echo "Backup completed: ${BACKUP_DIR}/${BACKUP_FILE}"
```

## Database Restore

### Restore from a Backup File

```bash
# Copy the backup file into the SQL Server container
docker cp ./backups/ServiceHub_Full.bak servicehub-sqlserver:/var/opt/mssql/backups/

# Stop the API to prevent connections during restore
docker stop servicehub-api

# Restore the database
docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "
ALTER DATABASE [ServiceHub] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [ServiceHub] FROM DISK = N'/var/opt/mssql/backups/ServiceHub_Full.bak' WITH REPLACE;
ALTER DATABASE [ServiceHub] SET MULTI_USER;
"

# Restart the API
docker start servicehub-api
```

### Point-in-Time Recovery

For point-in-time recovery, combine a full backup with transaction log backups:

```bash
# Restore full backup with NORECOVERY
docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "
ALTER DATABASE [ServiceHub] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [ServiceHub] FROM DISK = N'/var/opt/mssql/backups/ServiceHub_Full.bak' WITH NORECOVERY, REPLACE;
"

# Apply transaction log backups in sequence
docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "
RESTORE LOG [ServiceHub] FROM DISK = N'/var/opt/mssql/backups/ServiceHub_Log_20261209_010000.trn' WITH NORECOVERY;
RESTORE LOG [ServiceHub] FROM DISK = N'/var/opt/mssql/backups/ServiceHub_Log_20261209_020000.trn' WITH RECOVERY;
"

docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "ALTER DATABASE [ServiceHub] SET MULTI_USER;"
```

## Migrations in Production

### Apply Migrations Explicitly

ServiceHub does **not** auto-apply migrations in production. Migrations are only auto-applied in the Development environment via `ApplyMigrationsAndSeed()`. To apply migrations in production:

```bash
# Using the dotnet EF tool (requires the SDK image or local .NET SDK)
dotnet ef database update \
  --project src/ServiceHub.Infrastructure \
  --startup-project src/ServiceHub.Api \
  --connection "Server=sqlserver,1433;Database=ServiceHub;User Id=servicehub_app;Password=$DB_PASSWORD;TrustServerCertificate=True;"
```

### Generate a Migration Script for Review

Before applying migrations in production, generate a SQL script for review:

```bash
dotnet ef migrations script \
  --project src/ServiceHub.Infrastructure \
  --startup-project src/ServiceHub.Api \
  --output ./migrations/production_migration.sql \
  --idempotent
```

## Backup Verification

### Verify Backup Integrity

```bash
docker exec servicehub-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -Q "
RESTORE VERIFYONLY FROM DISK = N'/var/opt/mssql/backups/ServiceHub_Full.bak';
"
```

### Test Restore Procedure

Quarterly, perform a test restore to a staging environment to validate the backup and restore process:

1. Restore the latest backup to a staging SQL Server instance
2. Point a staging API instance at the restored database
3. Run the full test suite against the staging environment
4. Document any issues and update this procedure accordingly

## Retention Policy

| Backup Type | Frequency | Retention |
|-------------|-----------|-----------|
| Full database backup | Daily | 7 days |
| Transaction log backup | Every 15 minutes | 24 hours |
| Weekly full backup | Weekly | 4 weeks |
| Monthly full backup | Monthly | 12 months |

## Disaster Recovery Checklist

- [ ] Identify the most recent valid backup
- [ ] Provision a new SQL Server instance (or use existing)
- [ ] Restore the full backup
- [ ] Apply any pending transaction logs
- [ ] Run `dotnet ef database update` to ensure schema is current
- [ ] Update connection strings in the API configuration
- [ ] Restart the API service
- [ ] Verify health endpoint: `GET /health`
- [ ] Run smoke tests against critical endpoints

## Security Considerations

- Backup files may contain sensitive data (password hashes, personal information)
- Store backups in an encrypted location with restricted access
- Never commit backup files to version control
- Rotate backup encryption keys regularly
- Ensure `SA_PASSWORD` and `DB_PASSWORD` are stored in a secrets manager, not in plain text