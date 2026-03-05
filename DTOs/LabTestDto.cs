using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateLabTestRequestDto
{
    [Required(ErrorMessage = "Test name is required.")]
    [MaxLength(150, ErrorMessage = "Test name cannot exceed 150 characters.")]
    public string TestName { get; set; } = string.Empty;
}

public class LabTestResponseDto
{
    public int LabTestId { get; set; }
    public string TestName { get; set; } = string.Empty;
}
