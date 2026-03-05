using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateRoleRequestDto
{
    [Required(ErrorMessage = "Role name is required.")]
    [MaxLength(50, ErrorMessage = "Role name cannot exceed 50 characters.")]
    public string RoleName { get; set; } = string.Empty;
}

public class RoleResponseDto
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
}
