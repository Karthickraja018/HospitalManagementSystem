using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateDepartmentRequestDto
{
    [Required(ErrorMessage = "Department name is required.")]
    [MaxLength(100, ErrorMessage = "Department name cannot exceed 100 characters.")]
    public string DepartmentName { get; set; } = string.Empty;
}

public class DepartmentResponseDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}

public class AssignDoctorToDepartmentRequestDto
{
    [Required(ErrorMessage = "DoctorId is required.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "DepartmentId is required.")]
    public int DepartmentId { get; set; }
}
