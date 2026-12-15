-- ============================================================================
-- ServiceHub Database Initialization Script (Idempotent)
-- ============================================================================
-- This script is run by the db-init container on first startup.
-- It creates the ServiceHub database and the servicehub_app login/user
-- with minimal permissions. The API connects as servicehub_app, NOT as sa.
-- ============================================================================

-- Create the ServiceHub database if it does not exist
IF DB_ID(N'ServiceHub') IS NULL
BEGIN
    CREATE DATABASE [ServiceHub];
END
GO

-- Create the servicehub_app SQL login if it does not exist
-- Password is passed via sqlcmd -v DB_PASSWORD="..."
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = N'servicehub_app')
BEGIN
    CREATE LOGIN [servicehub_app] WITH PASSWORD = N'$(DB_PASSWORD)', DEFAULT_DATABASE = ServiceHub;
END
GO

-- Switch to the ServiceHub database
USE [ServiceHub];
GO

-- Create the servicehub_app database user if it does not exist
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'servicehub_app')
BEGIN
    CREATE USER [servicehub_app] FOR LOGIN [servicehub_app];
END
GO

-- Grant minimal permissions for runtime operations (SELECT, INSERT, UPDATE, DELETE, EXECUTE)
-- Schema modification (CREATE/ALTER/DROP) is NOT granted to the runtime account.
-- EF Core migrations must be applied separately using elevated credentials (sa).
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [servicehub_app];
GRANT EXECUTE ON SCHEMA::dbo TO [servicehub_app];
GO

-- ============================================================================
-- End of initialization script
-- ============================================================================