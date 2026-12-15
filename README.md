# ServiceHub - Service Booking & Appointment Management System

A full-stack service booking platform built with Clean Architecture, demonstrating professional software engineering practices.

## Architecture

```
ServiceHub
├── ServiceHub.Api          # ASP.NET Core Web API
├── ServiceHub.Application  # CQRS Commands/Queries, DTOs, Validators
├── ServiceHub.Domain       # Entities, Enums, Domain Rules
├── ServiceHub.Infrastructure # EF Core (SQL Server), Repositories, Authentication
├── ServiceHub.Tests        # Unit Tests (NUnit + Moq)
└── client                  # React + Vite Frontend
```

## Features

### Customer
- Browse and search services
- View service details and provider information
- Book appointments with real-time availability
- View and manage bookings
- Cancel bookings

### Provider
- Create and manage services
- Define weekly availability schedule
- View upcoming appointments
## Prerequisites

- .NET 9.0 SDK
- Node.js 20+
- SQL Server 2022+ (or Docker)
- Docker & Docker Compose (optional)

## Local Development Setup

### 1. Clone the repository
```bash
git clone <repository-url>
cd ServiceHub
```

### 2. Backend Setup
```bash
# Restore dependencies
dotnet restore

# Create database (requires SQL Server running)
dotnet ef database update --project src/ServiceHub.Infrastructure --startup-project src/ServiceHub.Api

# Run API
cd src/ServiceHub.Api
dotnet run
```

### 3. Frontend Setup
```bash
cd client
npm install
npm run dev
```

### 4. Run locally on Windows without Docker
The API needs a JWT key of at least 32 characters and a database. LocalDB works:

```bash
# Start the LocalDB instance once per machine
"C:/Program Files/Microsoft SQL Server/170/Tools/Binn/SqlLocalDB.exe" start MSSQLLocalDB

# Start the API (Development mode applies migrations and seed data)
cd src/ServiceHub.Api
JwtSettings__SecretKey="local-dev-secret-key-please-change-me-32chars" dotnet run --urls http://127.0.0.1:5000

# In a second terminal, start the frontend
cd client
npm run dev
```

- Frontend: http://127.0.0.1:5173
- API health: http://127.0.0.1:5000/health
- Swagger (Development only): http://127.0.0.1:5000/swagger

Do not commit `JwtSettings__SecretKey`. Use a different value outside local development.

### 5. Access the application
- Frontend: http://localhost:5173
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

## Docker Deployment

### Development
```bash
docker-compose up -d
```

This starts:
- SQL Server 2022 on port 1433
- API on port 5000
- Frontend on port 3000

### Production
```bash
# Set environment variables
cp .env.example .env
# Edit .env with your production values

docker-compose -f docker-compose.yml up -d --build
```

## Testing

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Key Design Decisions

1. **Clean Architecture** - Separation of concerns with clear layer boundaries
2. **CQRS/MediatR** - Commands and Queries for clear intent
3. **TPT Inheritance** - Normalized User/Customer/Provider tables
4. **Domain-Driven Design** - Rich domain models with business logic
5. **Repository Pattern** - Abstraction over data access
6. **FluentValidation** - Declarative validation rules
7. **AutoMapper** - Object-to-object mapping
8. **JWT Authentication** - Stateless auth with short-lived tokens
9. **SignalR** - Real-time notifications for booking updates

## License

This project is licensed under the MIT License.
- Confirm/reject booking requests
- Mark appointments as completed

### Admin
- Dashboard with system statistics
- User management
- Provider management
- Service oversight
- Booking management

## Technology Stack

### Backend
- **Framework**: ASP.NET Core 9.0
- **Architecture**: Clean Architecture + CQRS + MediatR
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT Bearer Tokens
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Testing**: NUnit + Moq + FluentAssertions
- **Real-time**: SignalR

### Frontend
- **Framework**: React 18 + Vite
- **Styling**: Tailwind CSS
- **State Management**: React Hook Form + React Context
- **Routing**: React Router v6
- **API Client**: Axios
- **Charts**: Recharts
- **UI Components**: Headless UI + Heroicons
- **Notifications**: React Hot Toast