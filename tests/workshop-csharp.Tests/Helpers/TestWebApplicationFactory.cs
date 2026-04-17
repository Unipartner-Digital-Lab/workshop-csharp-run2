using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using workshop_csharp.Infrastructure.Persistence;
using workshop_csharp.Domain.Entities;

namespace workshop_csharp.Tests.Helpers;

/// <summary>
/// Custom WebApplicationFactory for integration tests.
/// Uses in-memory SQLite so tests are isolated from the real database.
/// </summary>
public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? _connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<WorkshopDbContext>));
            if (descriptor is not null)
                services.Remove(descriptor);

            // Remove any existing DbConnection
            var dbConnectionDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbConnection));
            if (dbConnectionDescriptor is not null)
                services.Remove(dbConnectionDescriptor);

            // Create a shared in-memory SQLite connection (stays open for the lifetime of the factory)
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            services.AddDbContext<WorkshopDbContext>(options =>
                options.UseSqlite(_connection));
        });

        builder.UseEnvironment("Development");
    }

    /// <summary>
    /// Ensures the database is created and seeded before tests run.
    /// Call this in test setup.
    /// </summary>
    public async Task InitializeDatabaseAsync()
    {
        using var scope = base.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkshopDbContext>();
        await db.Database.EnsureCreatedAsync();

        var passwordHasher = scope.ServiceProvider.GetRequiredService<PasswordHasher<User>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var seeder = new DbSeeder(db, passwordHasher, config);
        await seeder.SeedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection?.Dispose();
        }
    }
}
