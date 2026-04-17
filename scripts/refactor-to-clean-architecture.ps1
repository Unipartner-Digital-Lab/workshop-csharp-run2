<#
.SYNOPSIS
    Refactors workshop-csharp to a Clean Architecture folder layout.

.DESCRIPTION
    Moves source folders to Clean Architecture layers:

        Models/            → Domain/Entities/
        Data/              → Infrastructure/Persistence/
        Services/          → Application/Services/
        Controllers/       → Api/Controllers/
        DTOs/              → Api/DTOs/

    Updates all namespace declarations and using directives.
    Moves the test project to a top-level tests/ folder.
    Updates the .sln references accordingly.

.NOTES
    Run from the solution root (where workshop-csharp.sln lives):
        pwsh -File scripts/refactor-to-clean-architecture.ps1

    The script is idempotent-safe: new directories are created with -Force
    so re-runs will not fail if they already exist.

    Namespace mapping:
        workshop_csharp.Models            → workshop_csharp.Domain.Entities
        workshop_csharp.Data              → workshop_csharp.Infrastructure.Persistence
        workshop_csharp.Data.Migrations   → workshop_csharp.Infrastructure.Persistence.Migrations
        workshop_csharp.Services          → workshop_csharp.Application.Services
        workshop_csharp.Controllers       → workshop_csharp.Api.Controllers
        workshop_csharp.DTOs.*            → unchanged (only physical folder moves)
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Resolve solution root (one level up from the scripts/ folder)
$Root = Split-Path $PSScriptRoot
Push-Location $Root

function Update-File {
    param(
        [string]$Path,
        [hashtable]$Replacements
    )
    $content = Get-Content $Path -Raw -Encoding UTF8
    foreach ($old in $Replacements.Keys) {
        $content = $content.Replace($old, $Replacements[$old])
    }
    Set-Content $Path -Value $content -Encoding UTF8 -NoNewline
    Write-Host "  updated  $Path"
}

try {
    Write-Host "`n=== 1. Creating new directory structure ===" -ForegroundColor Cyan
    $dirs = @(
        'Domain\Entities',
        'Infrastructure\Persistence\Migrations',
        'Application\Services',
        'Api\Controllers',
        'Api\DTOs\Auth',
        'Api\DTOs\Users'
    )
    foreach ($d in $dirs) {
        New-Item -ItemType Directory -Force $d | Out-Null
        Write-Host "  mkdir    $d"
    }

    Write-Host "`n=== 2. Copying files to new locations ===" -ForegroundColor Cyan
    $moves = @(
        # Domain/Entities
        @{ From = 'Models\User.cs';                    To = 'Domain\Entities\User.cs' },
        @{ From = 'Models\Course.cs';                  To = 'Domain\Entities\Course.cs' },
        @{ From = 'Models\Class.cs';                   To = 'Domain\Entities\Class.cs' },
        @{ From = 'Models\Enrollment.cs';              To = 'Domain\Entities\Enrollment.cs' },
        @{ From = 'Models\UserRole.cs';                To = 'Domain\Entities\UserRole.cs' },
        @{ From = 'Models\EnrollmentStatus.cs';        To = 'Domain\Entities\EnrollmentStatus.cs' },
        # Infrastructure/Persistence
        @{ From = 'Data\WorkshopDbContext.cs';         To = 'Infrastructure\Persistence\WorkshopDbContext.cs' },
        @{ From = 'Data\DbSeeder.cs';                  To = 'Infrastructure\Persistence\DbSeeder.cs' },
        @{ From = 'Data\Migrations\20260407100432_InitialCreate.cs';          To = 'Infrastructure\Persistence\Migrations\20260407100432_InitialCreate.cs' },
        @{ From = 'Data\Migrations\20260407100432_InitialCreate.Designer.cs'; To = 'Infrastructure\Persistence\Migrations\20260407100432_InitialCreate.Designer.cs' },
        @{ From = 'Data\Migrations\WorkshopDbContextModelSnapshot.cs';        To = 'Infrastructure\Persistence\Migrations\WorkshopDbContextModelSnapshot.cs' },
        # Application/Services
        @{ From = 'Services\AuthService.cs';           To = 'Application\Services\AuthService.cs' },
        @{ From = 'Services\TokenService.cs';          To = 'Application\Services\TokenService.cs' },
        # Api/Controllers
        @{ From = 'Controllers\AuthController.cs';     To = 'Api\Controllers\AuthController.cs' },
        @{ From = 'Controllers\UsersController.cs';    To = 'Api\Controllers\UsersController.cs' },
        # Api/DTOs (namespace unchanged)
        @{ From = 'DTOs\Auth\AuthResponse.cs';         To = 'Api\DTOs\Auth\AuthResponse.cs' },
        @{ From = 'DTOs\Auth\RegisterRequest.cs';      To = 'Api\DTOs\Auth\RegisterRequest.cs' },
        @{ From = 'DTOs\Auth\LoginRequest.cs';         To = 'Api\DTOs\Auth\LoginRequest.cs' },
        @{ From = 'DTOs\Users\UserResponse.cs';        To = 'Api\DTOs\Users\UserResponse.cs' },
        @{ From = 'DTOs\Users\UpdateRoleRequest.cs';   To = 'Api\DTOs\Users\UpdateRoleRequest.cs' }
    )
    foreach ($m in $moves) {
        Copy-Item $m.From $m.To -Force
        Write-Host "  copied   $($m.From) → $($m.To)"
    }

    Write-Host "`n=== 3. Updating namespaces ===" -ForegroundColor Cyan

    # Domain/Entities — namespace declaration only
    foreach ($f in Get-ChildItem 'Domain\Entities\*.cs') {
        Update-File $f.FullName @{
            'namespace workshop_csharp.Models;' = 'namespace workshop_csharp.Domain.Entities;'
        }
    }

    # Infrastructure/Persistence
    Update-File 'Infrastructure\Persistence\WorkshopDbContext.cs' @{
        'using workshop_csharp.Models;'   = 'using workshop_csharp.Domain.Entities;'
        'namespace workshop_csharp.Data;' = 'namespace workshop_csharp.Infrastructure.Persistence;'
    }
    Update-File 'Infrastructure\Persistence\DbSeeder.cs' @{
        'using workshop_csharp.Models;'   = 'using workshop_csharp.Domain.Entities;'
        'namespace workshop_csharp.Data;' = 'namespace workshop_csharp.Infrastructure.Persistence;'
    }

    # Migrations — namespace + entity type strings referenced by EF Core
    $migrationReplacements = @{
        'namespace workshop_csharp.Data.Migrations'   = 'namespace workshop_csharp.Infrastructure.Persistence.Migrations'
        'using workshop_csharp.Data;'                 = 'using workshop_csharp.Infrastructure.Persistence;'
        '"workshop_csharp.Models.Class"'              = '"workshop_csharp.Domain.Entities.Class"'
        '"workshop_csharp.Models.Course"'             = '"workshop_csharp.Domain.Entities.Course"'
        '"workshop_csharp.Models.Enrollment"'         = '"workshop_csharp.Domain.Entities.Enrollment"'
        '"workshop_csharp.Models.User"'               = '"workshop_csharp.Domain.Entities.User"'
    }
    foreach ($f in Get-ChildItem 'Infrastructure\Persistence\Migrations\*.cs') {
        Update-File $f.FullName $migrationReplacements
    }

    # Application/Services
    Update-File 'Application\Services\AuthService.cs' @{
        'using workshop_csharp.Data;'       = 'using workshop_csharp.Infrastructure.Persistence;'
        'using workshop_csharp.Models;'     = 'using workshop_csharp.Domain.Entities;'
        'namespace workshop_csharp.Services;' = 'namespace workshop_csharp.Application.Services;'
    }
    Update-File 'Application\Services\TokenService.cs' @{
        'using workshop_csharp.Models;'     = 'using workshop_csharp.Domain.Entities;'
        'namespace workshop_csharp.Services;' = 'namespace workshop_csharp.Application.Services;'
    }

    # Api/Controllers
    Update-File 'Api\Controllers\AuthController.cs' @{
        'using workshop_csharp.Services;'       = 'using workshop_csharp.Application.Services;'
        'namespace workshop_csharp.Controllers;' = 'namespace workshop_csharp.Api.Controllers;'
    }
    Update-File 'Api\Controllers\UsersController.cs' @{
        'using workshop_csharp.Data;'           = 'using workshop_csharp.Infrastructure.Persistence;'
        'using workshop_csharp.Models;'         = 'using workshop_csharp.Domain.Entities;'
        'namespace workshop_csharp.Controllers;' = 'namespace workshop_csharp.Api.Controllers;'
    }

    # Program.cs
    Update-File 'Program.cs' @{
        'using workshop_csharp.Data;'     = 'using workshop_csharp.Infrastructure.Persistence;'
        'using workshop_csharp.Models;'   = 'using workshop_csharp.Domain.Entities;'
        'using workshop_csharp.Services;' = 'using workshop_csharp.Application.Services;'
    }

    Write-Host "`n=== 4. Removing old source folders ===" -ForegroundColor Cyan
    foreach ($d in @('Models', 'Data', 'Services', 'Controllers', 'DTOs')) {
        Remove-Item $d -Recurse -Force
        Write-Host "  removed  $d\"
    }

    Write-Host "`n=== 5. Moving test project to tests/ ===" -ForegroundColor Cyan
    New-Item -ItemType Directory -Force 'tests' | Out-Null
    Move-Item 'workshop-csharp.Tests' 'tests\workshop-csharp.Tests' -Force
    Write-Host "  moved    workshop-csharp.Tests → tests\workshop-csharp.Tests"

    # Fix ProjectReference depth: .\ → ..\..\
    Update-File 'tests\workshop-csharp.Tests\workshop-csharp.Tests.csproj' @{
        '<ProjectReference Include="..\workshop-csharp.csproj" />' = '<ProjectReference Include="..\..\workshop-csharp.csproj" />'
    }

    # Fix using statements in test helpers
    Update-File 'tests\workshop-csharp.Tests\Helpers\TestWebApplicationFactory.cs' @{
        'using workshop_csharp.Data;'   = 'using workshop_csharp.Infrastructure.Persistence;'
        'using workshop_csharp.Models;' = 'using workshop_csharp.Domain.Entities;'
    }

    Write-Host "`n=== 6. Updating workshop-csharp.csproj Compile Remove paths ===" -ForegroundColor Cyan
    Update-File 'workshop-csharp.csproj' @{
        '<Compile Remove="workshop-csharp.Tests/**" />'          = '<Compile Remove="tests/**" />'
        '<Content Remove="workshop-csharp.Tests/**" />'          = '<Content Remove="tests/**" />'
        '<EmbeddedResource Remove="workshop-csharp.Tests/**" />' = '<EmbeddedResource Remove="tests/**" />'
        '<None Remove="workshop-csharp.Tests/**" />'             = '<None Remove="tests/**" />'
    }

    Write-Host "`n=== 7. Updating solution references ===" -ForegroundColor Cyan
    # workshop-csharp uses the new .slnx XML format — update it directly
    $slnx = 'workshop-csharp.slnx'
    Update-File $slnx @{
        'workshop-csharp.Tests/workshop-csharp.Tests.csproj' = 'tests/workshop-csharp.Tests/workshop-csharp.Tests.csproj'
    }
    Write-Host "  slnx updated"

    Write-Host "`n=== Done! Verify with: dotnet build ===" -ForegroundColor Green
}
finally {
    Pop-Location
}
