# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Personal portfolio website with a .NET 8 REST API backend and Blazor Server frontend. The API is deployed to Azure at `https://rhsportfolio.azurewebsites.net`.

## Common Commands

### Build & Run
```bash
# Run full stack locally (MSSQL + API)
docker compose up

# Run API only (requires local SQL Server)
dotnet run --project src/RHS.API/RHS.API.csproj

# Run Blazor frontend
dotnet run --project src/RHS.Webapp/RHS.Webapp.csproj
```

### Database
```bash
# Apply migrations (pass connection string explicitly)
dotnet ef database update --connection "<conn>" --project ./src/RHS.API/RHS.API.csproj

# Run standalone MSSQL container
docker run --name rhs_dev.db -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=yourStrong(!)Password -e MSSQL_PID=Developer -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
# Connection string: Data Source=localhost,1433;Database=rhs_dev.db;Application Name=RHS;Integrated Security=false;User ID=SA;Password=yourStrong(!)Password;TrustServerCertificate=True;
```

### Testing
```bash
# Run all tests
dotnet test

# Run a specific test project
dotnet test src/Test/RHS.API.IntegrationTests/RHS.API.IntegrationTests.csproj
dotnet test src/Test/RHS.Application.Test/RHS.Application.Test.csproj
dotnet test src/Test/RHS.Domain.Test/RHS.Domain.Test.csproj

# Run a single test class or method
dotnet test --filter "FullyQualifiedName~ResumeControllerTests"
dotnet test --filter "FullyQualifiedName~CreateResumeCommandHandlerTests.Handle_ShouldReturnSuccess"
```

## Architecture

Clean Architecture with CQRS via MediatR:

```
RHS.API → RHS.Application (CQRS) → RHS.Domain
                ↓
          RHS.Infrastructure (Repositories)
                ↓
          RHS.Persistence (EF Core + SQL Server)
```

**RHS.Domain** — Aggregate roots (`ResumeEntity`, `ProjectEntity`), value objects (`Email`, `Address`, `FullName`, `ResumeId`, `ProjectId`), and shared base types (`Entity<TId>`, `AggregateRoot<TId>`, `ValueObject`, `Result<T>`, `Error`). No dependencies except `EnsureThatCore`.

**RHS.Application** — MediatR command/query handlers under `CQRS/Command/` and `CQRS/Query/`. DTOs with FluentValidation validators in `CQRS/DTO/`. `IDispatcher`/`Dispatcher` wraps MediatR for type safety.

**RHS.Infrastructure** — Repository implementations with explicit transaction management (`ResumeRepository`, `ProjectRepository`).

**RHS.Persistence** — `ApplicationDbContext` (implements `IApplicationDbContext`), EF Core entity configs, migrations, and seed data. Uses snake_case naming convention. Skips seeding when `ASPNETCORE_ENVIRONMENT=Testing`.

**RHS.API** — Controllers inherit `BaseController` which has `FromResult<T>()` helpers that convert `Result<T>` to HTTP responses wrapped in `Envelope<T>`. Auto-runs migrations on startup in development. Exception middleware catches unhandled errors.

**RHS.Webapp** — Blazor Server (.NET 10), early stage. Will consume the API.

## Key Patterns

- **Result pattern**: Domain operations return `Result<T>` — never throw exceptions for business errors. `BaseController.FromResult<T>()` maps these to HTTP responses.
- **CQRS**: Commands mutate state via repositories; queries read via `IApplicationDbContext` directly. Route via `IDispatcher`.
- **Value Objects**: Immutable, validated on construction using `EnsureThatCore` guard clauses.
- **Response envelope**: All API responses are wrapped in `Envelope<T>` with `Result` and `ErrorMessage` fields.

## Testing Setup

Integration tests use `Testcontainers.MsSql` — a real SQL Server container spun up per test session. `RHSWebApplicationFactory` sets `ASPNETCORE_ENVIRONMENT=Testing` (skips seed data). `BaseIntegrationTest` clears tables before each test. No mocking of the database layer in integration tests.

Unit tests in `RHS.Application.Test` and `RHS.Domain.Test` test handlers and domain logic in isolation using the `Helpers` project for test data generation.

## CI/CD

GitHub Actions (`.github/workflows/master_rhsportfolio.yml`) triggers on push to `master`. Pipeline: restore → build → test → publish → deploy to Azure Web Apps. Testcontainers requires `TESTCONTAINERS_RYUK_DISABLED=true` in CI.
