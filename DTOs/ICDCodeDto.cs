using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateICDCodeRequestDto
{
    [Required(ErrorMessage = "ICD code is required.")]
    [MaxLength(10, ErrorMessage = "ICD code cannot exceed 10 characters.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;
}

public class ICDCodeResponseDto
{
    public int ICDId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
