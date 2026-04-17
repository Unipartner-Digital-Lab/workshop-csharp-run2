# workshop-csharp Development Guidelines

## Active Technologies

- C# 14 / .NET 10 (net10.0) + ASP.NET Core Web API, Entity Framework Core, Microsoft.AspNetCore.Authentication.JwtBearer

## Project Structure

```text
Domain/Entities/      # Entity models
Infrastructure/       # EF Core context, seeder, migrations
Application/Services/ # AuthService, TokenService
Api/Controllers/      # API controllers
Api/DTOs/             # Request/Response records
specs/                # Generic + per-feature specifications
docs/                 # Workshop and feature documentation
tests/                # MSTest integration tests
.github/agents/       # specify, implement, test agents
```

## Agent Workflow

Features follow the **Specify → Implement → Test** cycle:
1. `@specify` — creates specifications under `specs/<feature>/`
2. `@implement` — builds the feature from specs, calls `@test`, commits on a feature branch
3. `@test` — creates/runs integration tests, can be invoked standalone or by `@implement`

## Commands

```pwsh
dotnet restore && dotnet build     # Build
dotnet run --project workshop-csharp.csproj  # Run (auto-migrates and seeds)
dotnet test                        # Run tests
```

## Code Style

C# 14 / .NET 10 (net10.0): Follow standard conventions

## Terminal Preferences

- Use `pwsh.exe` as the terminal.

## Development Environment

- Utilize Microsoft Visual Studio Enterprise 2026 (18.4.3) for development.

<!-- MANUAL ADDITIONS START -->
<!-- MANUAL ADDITIONS END -->
