using System.ComponentModel.DataAnnotations;

namespace workshop_csharp.DTOs.Auth;

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);
