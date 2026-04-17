namespace workshop_csharp.DTOs.Auth;

public record AuthResponse(string Token, DateTime ExpiresAt);
