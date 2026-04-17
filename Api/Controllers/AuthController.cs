using Microsoft.AspNetCore.Mvc;
using workshop_csharp.DTOs.Auth;
using workshop_csharp.Application.Services;

namespace workshop_csharp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService authService, TokenService tokenService) : ControllerBase
{
    /// <summary>
    /// Register a new user. Default role is Student.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = await authService.RegisterAsync(request);
        if (user is null)
            return Conflict(new { error = "Email already registered" });

        return Created($"/api/users/{user.Id}", new
        {
            user.Id,
            user.Name,
            user.Email,
            Role = user.Role.ToString()
        });
    }

    /// <summary>
    /// Login and receive a JWT token.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await authService.ValidateCredentialsAsync(request);
        if (user is null)
            return Unauthorized(new { error = "Invalid credentials" });

        var token = tokenService.GenerateToken(user);
        var expiresAt = tokenService.GetExpiration();

        return Ok(new AuthResponse(token, expiresAt));
    }
}
