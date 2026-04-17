using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workshop_csharp.Infrastructure.Persistence;
using workshop_csharp.DTOs.Users;
using workshop_csharp.Domain.Entities;

namespace workshop_csharp.Api.Controllers;

/// <summary>
/// Administrator-only endpoints for managing users and roles.
/// This is a REFERENCE IMPLEMENTATION for workshop participants.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class UsersController(WorkshopDbContext db) : ControllerBase
{
    /// <summary>
    /// List all users with optional search and filtering.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        page = Math.Max(page, 1);

        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(u => u.Name.ToLower().Contains(term)
                                  || u.Email.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, true, out var roleEnum))
        {
            query = query.Where(u => u.Role == roleEnum);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(u => u.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserResponse(u.Id, u.Name, u.Email, u.Role.ToString(), u.IsActive, u.CreatedAt))
            .ToListAsync();

        return Ok(new { items, totalCount, page, pageSize });
    }

    /// <summary>
    /// Get a single user by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        return Ok(new UserResponse(user.Id, user.Name, user.Email, user.Role.ToString(), user.IsActive, user.CreatedAt));
    }

    /// <summary>
    /// Update a user's role.
    /// </summary>
    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleRequest request)
    {
        if (!Enum.TryParse<UserRole>(request.Role, true, out var newRole))
            return BadRequest(new { error = $"Invalid role: {request.Role}. Valid roles: {string.Join(", ", Enum.GetNames<UserRole>())}" });

        var user = await db.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        user.Role = newRole;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new UserResponse(user.Id, user.Name, user.Email, user.Role.ToString(), user.IsActive, user.CreatedAt));
    }

    /// <summary>
    /// Deactivate a user account (soft delete).
    /// </summary>
    [HttpPut("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new UserResponse(user.Id, user.Name, user.Email, user.Role.ToString(), user.IsActive, user.CreatedAt));
    }
}
