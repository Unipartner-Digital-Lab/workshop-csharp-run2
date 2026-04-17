# Research: Workshop API Scaffold

**Branch**: `001-workshop-api-scaffold` | **Date**: 2025-07-20

## Research Summary

All technology choices were pre-determined by the project specification and
constitution. No NEEDS CLARIFICATION items existed in the Technical Context.
This document records the rationale for each key decision.

## Decision 1: Authentication — JWT Bearer Tokens

**Decision**: Use `Microsoft.AspNetCore.Authentication.JwtBearer` with
symmetric key signing (HMAC-SHA256).

**Rationale**: JWT is the standard for stateless API authentication in ASP.NET
Core. Symmetric signing keeps configuration simple (one shared secret in
`appsettings.json`). Asymmetric signing (RSA/ECDSA) would add unnecessary
complexity for a workshop context.

**Alternatives considered**:
- Cookie-based auth: Requires CSRF protection, less suitable for API-only usage.
- ASP.NET Identity with default cookie handler: Too opinionated, adds UI
  scaffolding dependencies.
- OAuth2/OpenID Connect with external provider: Requires external service,
  violates Constitution Principle V (Simplicity).

## Decision 2: Password Hashing — ASP.NET Core Identity PasswordHasher

**Decision**: Use `Microsoft.AspNetCore.Identity.PasswordHasher<User>` for
password hashing without the full Identity framework (no IdentityDbContext,
no UserManager, no SignInManager).

**Rationale**: The `PasswordHasher<T>` class is available standalone and uses
PBKDF2 with 600k iterations (OWASP recommended). Using the full Identity
framework would add tables, migrations, and abstractions that obscure the
educational purpose of the workshop.

**Alternatives considered**:
- Full ASP.NET Identity: Too many generated tables and hidden behavior.
- BCrypt.Net: Adds a third-party dependency (Constitution Principle V).
- SHA256/plain hashing: Insecure, violates Constitution Principle VI.

## Decision 3: Controller Pattern — Direct DbContext Injection

**Decision**: Controllers inject `WorkshopDbContext` directly for CRUD
operations. No repository pattern. No service layer for entity CRUD.

**Rationale**: Constitution Principle II (Convention Over Configuration)
requires predictable patterns that agents can reproduce. A controller that
directly queries DbContext is the simplest pattern. Adding a repository or
service layer doubles the number of files per entity without adding value
in a workshop context. `AuthService` and `TokenService` exist only because
authentication logic is cross-cutting and reused.

**Alternatives considered**:
- Repository pattern: Adds abstraction without benefit for direct EF queries.
- MediatR/CQRS: Massively over-engineered for 4 entities in a workshop.
- Minimal APIs: Less discoverable for workshop participants; agents produce
  cleaner output with controller-based patterns.

## Decision 4: Database Seeding — CLI Argument

**Decision**: Seed the database via `dotnet run -- --seed` command-line
argument parsed in `Program.cs`. Seeding creates tables (via
`EnsureCreated` or migrations) and inserts sample data idempotently.

**Rationale**: Constitution Development Workflow #2 requires a seed command.
Using a CLI argument keeps it simple and avoids needing a separate console
project or script. `EnsureCreated` is appropriate because the workshop
resets the database frequently; migrations are used for schema definition
but the seed command can recreate from scratch.

**Alternatives considered**:
- Separate console project: Adds project complexity.
- `dotnet ef database update` + SQL seed scripts: Requires EF CLI tool,
  adds setup steps.
- Auto-seed on startup: Violates idempotency requirement if not guarded,
  slows every startup.

## Decision 5: Test Infrastructure — WebApplicationFactory

**Decision**: Use `WebApplicationFactory<Program>` from
`Microsoft.AspNetCore.Mvc.Testing` with an in-memory SQLite database
for integration tests.

**Rationale**: Constitution Principle IV requires a pre-configured test
infrastructure. `WebApplicationFactory` is the standard ASP.NET Core
testing pattern. Using SQLite `:memory:` for tests ensures isolation
without file system side effects. The factory is configured once in a
shared `TestWebApplicationFactory` class that the `test-architect` agent
references.

**Alternatives considered**:
- TestServer directly: Lower-level, more boilerplate.
- Docker-based test database: Violates Constitution Principle V.
- Mocking DbContext: Too many mocks, brittle tests, poor coverage.

## Decision 6: Project Structure — Flat Folders in Single Project

**Decision**: Models, Controllers, Data, Services, DTOs as top-level
folders in the single API project. No feature-folder organization.

**Rationale**: Constitution Principle I (Workshop-First) prioritizes
learnability. A flat structure where "all models are in Models/" is
immediately discoverable. Feature-folder organization (grouping by
entity) is harder for agents to navigate and for participants to
understand in a 2-hour workshop.

**Alternatives considered**:
- Feature folders (Courses/, Classes/, etc.): Harder for agents to
  template; participants must learn the grouping convention first.
- Clean Architecture (layers as projects): Massive over-engineering
  for 4 entities.

## Decision 7: NuGet Packages Required

Based on the decisions above, the following packages are needed:

| Package | Purpose |
| ------- | ------- |
| `Microsoft.EntityFrameworkCore.Sqlite` | SQLite database provider |
| `Microsoft.EntityFrameworkCore.Design` | EF Core tooling for migrations |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT token validation |
| `Microsoft.AspNetCore.Mvc.Testing` | WebApplicationFactory for tests |
| `MSTest.TestFramework` | MSTest assertions and attributes |
| `MSTest.TestAdapter` | MSTest test discovery/execution |
| `Microsoft.NET.Test.Sdk` | Test SDK infrastructure |
| `Microsoft.EntityFrameworkCore.InMemory` | In-memory provider for tests (optional, SQLite `:memory:` preferred) |

No additional third-party packages are needed. All packages are
Microsoft-maintained and part of the standard ASP.NET Core ecosystem.
