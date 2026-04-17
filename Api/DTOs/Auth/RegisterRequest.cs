using System.ComponentModel.DataAnnotations;

namespace workshop_csharp.DTOs.Auth;

public record RegisterRequest(
    [Required, MaxLength(200)] string Name,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(6)] string Password);
