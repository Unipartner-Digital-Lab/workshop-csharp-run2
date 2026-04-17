# workshop-csharp

A pre-configured ASP.NET Core Web API scaffold for a GitHub Copilot workshop.  
Participants use custom Copilot agents to **specify**, **implement**, and **test** REST API features as learning exercises in context engineering.

## Quick Start

```pwsh
# 1. Restore and build
dotnet restore && dotnet build

# 2. Run the API  (database is created and seeded automatically on first start)
dotnet run --project workshop-csharp.csproj

# 3. Run tests
dotnet test
```

The browser opens at **`http://localhost:5002/scalar/v1`** — an interactive API explorer.

Full setup instructions → [`docs/SETUP.md`](docs/SETUP.md)

## Workshop

| Resource | Path |
| -------- | ---- |
| Environment setup | `docs/SETUP.md` |
| Architecture & conventions | `docs/ARCHITECTURE.md` |
| Exercises | `docs/EXERCISES.md` |
| Specifications | `specs/` |
| specify agent | `.github/agents/specify.agent.md` |
| implement agent | `.github/agents/implement.agent.md` |
| test agent | `.github/agents/test.agent.md` |

## Pre-built endpoints

| Route | Auth | Description |
| ----- | ---- | ----------- |
| `POST /api/auth/register` | Public | Register a new user |
| `POST /api/auth/login` | Public | Get a JWT token |
| `GET/PUT /api/users` | Administrator | Manage users and roles |

## Technology stack

- **Runtime**: .NET 10 / C# 14
- **Framework**: ASP.NET Core Web API
- **Database**: SQLite + Entity Framework Core (code-first)
- **Auth**: JWT Bearer tokens
- **Tests**: MSTest + `WebApplicationFactory`
- **API explorer**: Scalar (dev only — `http://localhost:5002/scalar/v1`)
