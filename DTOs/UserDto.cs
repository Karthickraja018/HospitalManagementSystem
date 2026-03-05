using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class RegisterUserRequestDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(255, ErrorMessage = "Password cannot exceed 255 characters.")]
    public string Password { get; set; } = string.Empty;
}

public class UserResponseDto
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<string> Roles { get; set; } = [];
}

public class AssignRoleRequestDto
{
    [Required(ErrorMessage = "UserId is required.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "RoleId is required.")]
    public int RoleId { get; set; }
}
