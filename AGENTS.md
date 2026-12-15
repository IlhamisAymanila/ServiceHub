# ServiceHub Agent Guidelines

## Project Overview
ServiceHub is a service booking and appointment management platform built with Clean Architecture (ASP.NET Core 9 + React + Vite + SQL Server).

Solution layout:
- `src/ServiceHub.Api` — ASP.NET Core Web API (controllers, middleware, Program.cs)
- `src/ServiceHub.Application` — CQRS commands/queries, handlers, validators, DTOs, interfaces
- `src/ServiceHub.Domain` — entities, enums, domain rules, interfaces
- `src/ServiceHub.Infrastructure` — EF Core (SQL Server), repositories, authentication, services
- `tests/ServiceHub.Tests` — NUnit + Moq + FluentAssertions unit and integration tests
- `client` — React 18 + Vite frontend

## Permanent Project Governance (MANDATORY)

Every AI coding agent must follow these rules for every task:

1. **Read `SERVICEHUB_ROADMAP.md` before every task.** It is the canonical project source of truth.
2. **Read `AGENTS.md` and `README.md`** to understand project structure and setup.
3. **Preserve the established phase structure** in `SERVICEHUB_ROADMAP.md`. Do not create, remove, or rename phases.
4. **Identify the active phase before implementation.** Confirm which phase the task belongs to and its current status.
5. **Never claim completion without actual verification.** A phase is `VERIFIED COMPLETE` only when its acceptance criteria have been checked against the actual repository and relevant build/test/security/deployment results.
6. **Update `SERVICEHUB_ROADMAP.md` after completed tasks.** Record evidence, remaining work, outstanding issues, and status changes.
7. **Record evidence and remaining work.** Cite actual files, migrations, and test results — never invent historical completion evidence.
8. **Never skip phases or start a new phase without user approval.** Phases must be completed in order: 1 → 1.1 → 2 → 3 → 4 → 5 → 6 → 7 → 8.
9. **Treat `SERVICEHUB_ROADMAP.md` as the canonical project source of truth.** When context is missing, reconstruct project status from repository documentation rather than inventing a new roadmap.
10. **Do not modify application source code outside the scope of the approved active phase.**

## Established Phases (in order)
1. Security Hardening
1.1. Security Remediation
2. Password Reset & Email Integration
3. Production Readiness & Reliability
4. Advanced API & Frontend Security
5. Database & Infrastructure Reliability
6. Observability, Audit & Monitoring
7. CI/CD & Deployment
8. Security Audit & Final QA

## Common Commands
- `dotnet test` — run all backend tests
- `dotnet ef database update --project src/ServiceHub.Infrastructure --startup-project src/ServiceHub.Api` — create/update database
- `cd src/ServiceHub.Api && dotnet run` — run API
- `cd client && npm install && npm run dev` — run frontend