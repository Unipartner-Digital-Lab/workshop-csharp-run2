using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using workshop_csharp.Infrastructure.Persistence;
using workshop_csharp.DTOs.Auth;
using workshop_csharp.Domain.Entities;

namespace workshop_csharp.Application.Services;

/// <summary>
/// Handles user registration and credential validation.
/// </summary>
public class AuthService(WorkshopDbContext db, PasswordHasher<User> passwordHasher)
{
    /// <summary>
    /// Registers a new user with the Student role.
    /// Returns the created user, or null if the email already exists.
    /// </summary>
    public async Task<User?> RegisterAsync(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Email == request.Email))
            return null;

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            Role = UserRole.Student,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    }

    /// <summary>
    /// Validates login credentials.
    /// Returns the user if valid, or null if invalid.
    /// </summary>
    public async Task<User?> ValidateCredentialsAsync(LoginRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null || !user.IsActive)
            return null;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
