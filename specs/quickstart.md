# Quickstart

> **Living document.** Update when setup steps change.

## Prerequisites

- .NET 10 SDK ([download](https://dotnet.microsoft.com/download/dotnet/10.0))
- Visual Studio 2022+ or VS Code with C# Dev Kit
- GitHub Copilot extension (active subscription)

## Get Running

```pwsh
# 1. Clone and enter the repository
git clone <repo-url>
cd workshop-csharp

# 2. Restore and build
dotnet restore && dotnet build

# 3. Run the API (database is created and seeded automatically on first start)
dotnet run --project workshop-csharp.csproj
```

The API starts at `http://localhost:5002`.  
Scalar API explorer: `http://localhost:5002/scalar/v1` (Development only).

## Verify Setup

```pwsh
# Register a new user
$body = '{"name":"Test User","email":"test@workshop.local","password":"Test123!"}'
Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/auth/register -ContentType "application/json" -Body $body

# Login as admin
$login = '{"email":"admin@workshop.local","password":"Admin123!"}'
$result = Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/auth/login -ContentType "application/json" -Body $login
$token = $result.token

# List users (admin only)
Invoke-RestMethod -Uri http://localhost:5002/api/users -Headers @{ Authorization = "Bearer $token" }
```

## Run Tests

```pwsh
dotnet test
```

## Key Files

| File | Purpose |
| ---- | ------- |
| `Program.cs` | App entry point, service configuration, middleware |
| `Domain/Entities/` | EF Core entity models |
| `Infrastructure/Persistence/WorkshopDbContext.cs` | Database context |
| `Api/Controllers/AuthController.cs` | Register + Login (pre-built) |
| `Api/Controllers/UsersController.cs` | Admin user management (pre-built) |
| `Application/Services/` | AuthService, TokenService |
| `specs/` | Generic + feature specifications |
| `docs/` | Workshop documentation |
| `.github/agents/` | Custom Copilot agent instructions |
