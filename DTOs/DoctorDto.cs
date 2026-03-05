using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateDoctorRequestDto
{
    [Required(ErrorMessage = "UserId is required.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "License number is required.")]
    [MaxLength(100, ErrorMessage = "License number cannot exceed 100 characters.")]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(150, ErrorMessage = "Qualification cannot exceed 150 characters.")]
    public string? Qualification { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Experience years must be 0 or greater.")]
    public int? ExperienceYears { get; set; }

    public AddressRequestDto? Address { get; set; }
}

public class UpdateDoctorRequestDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(150, ErrorMessage = "Qualification cannot exceed 150 characters.")]
    public string? Qualification { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Experience years must be 0 or greater.")]
    public int? ExperienceYears { get; set; }

    public AddressRequestDto? Address { get; set; }
}

public class DoctorResponseDto
{
    public int DoctorId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Qualification { get; set; }
    public int? ExperienceYears { get; set; }
    public bool IsActive { get; set; }
    public AddressResponseDto? Address { get; set; }
    public IEnumerable<string> Departments { get; set; } = [];
}

public class DoctorSummaryDto
{
    public int DoctorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string? Qualification { get; set; }
}
