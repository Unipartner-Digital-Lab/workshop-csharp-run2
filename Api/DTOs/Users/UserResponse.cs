namespace workshop_csharp.DTOs.Users;

public record UserResponse(
    int Id,
    string Name,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt);
