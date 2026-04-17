using System.ComponentModel.DataAnnotations;

namespace workshop_csharp.DTOs.Users;

public record UpdateRoleRequest([Required] string Role);
