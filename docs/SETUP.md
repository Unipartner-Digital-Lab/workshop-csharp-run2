# Environment Setup Guide

Get the workshop project running in under 10 minutes.

## Prerequisites

| Tool | Version | Download |
| ---- | ------- | -------- |
| .NET SDK | 10.0+ | https://dotnet.microsoft.com/download |
| Visual Studio 2022+ **or** VS Code + C# Dev Kit | Latest | https://visualstudio.microsoft.com |
| GitHub Copilot extension | Active subscription | Built-in to VS 2022+ / VS Code extension |

Verify your SDK:
```pwsh
dotnet --version   # must show 10.x.x
```

---

## Step 1 — Clone the repository

```pwsh
git clone https://uipp.visualstudio.com/Digital%20Lab/_git/workshop-csharp
cd workshop-csharp
```

---

## Step 2 — Restore & build

```pwsh
dotnet restore
dotnet build
```

Expected output: `Build succeeded. 0 Error(s)`

---

## Step 3 — Run the API

```pwsh
dotnet run --project workshop-csharp.csproj
```

On **first start** the app automatically creates `workshop.db`, applies migrations, and seeds all sample data — no extra step needed.

The API starts at:
- `http://localhost:5002`

The browser opens automatically to the **Scalar API explorer**:  
`http://localhost:5002/scalar/v1`

OpenAPI spec (dev only): `http://localhost:5002/openapi/v1.json`

> **Tip (VS Code)**: Install the [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension to send requests directly from `.http` files.

---

## Step 4 — Verify setup

Open a **second terminal** and run these commands:

**Register a new user:**
```pwsh
$body = '{"name":"Test User","email":"test@workshop.local","password":"Test123!"}'
Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/auth/register -ContentType "application/json" -Body $body
```

**Login as admin:**
```pwsh
$login = '{"email":"admin@workshop.local","password":"Admin123!"}'
$result = Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/auth/login -ContentType "application/json" -Body $login
$token = $result.token
```

**List all users (admin only):**
```pwsh
Invoke-RestMethod -Uri http://localhost:5002/api/users -Headers @{ Authorization = "Bearer $token" }
```

Expected: a paginated list containing 6 seeded users.

---

## Step 5 — Run the tests

```pwsh
dotnet test
```

Expected: `1 Passed, 0 Failed`

---

## Seeded accounts

| Role | Email | Password |
| ---- | ----- | -------- |
| Administrator | `admin@workshop.local` | `Admin123!` |
| Manager | `maria@workshop.local` | `Manager123!` |
| Teacher | `smith@workshop.local` | `Teacher123!` |
| Teacher | `johnson@workshop.local` | `Teacher123!` |
| Student | `alice@workshop.local` | `Student123!` |
| Student | `bob@workshop.local` | `Student123!` |

---

## Using the custom agents

Open the Copilot Chat panel in Visual Studio or VS Code:

| Agent | How to invoke | What it does |
| ----- | ------------- | ------------ |
| `specify` | `@specify Specify CRUD endpoints for Course` | Creates feature specifications under `specs/` |
| `implement` | `@implement courses-crud` | Implements a specified feature, calls `@test`, commits |
| `test` | `@test Create and run tests for CoursesController` | Creates and runs integration tests |

Or use the prompt files from the `.github/prompts/` folder.

---

## Troubleshooting

| Problem | Fix |
| ------- | --- |
| `dotnet: command not found` | Install .NET 10 SDK and restart terminal |
| Port 5002 already in use | Kill the process: `netstat -ano \| findstr :5002` then `taskkill /PID <id> /F` |
| `workshop.db` locked error | Stop any running API process, then delete `workshop.db` and restart |
| `ef` command not found | `dotnet tool install --global dotnet-ef` |
| Copilot agent not responding | Ensure GitHub Copilot is signed in and the `.github/agents/` files are committed |
