using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreatePatientRequestDto
{
    [Required(ErrorMessage = "UserId is required.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "MRN is required.")]
    [MaxLength(50, ErrorMessage = "MRN cannot exceed 50 characters.")]
    public string MRN { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    public DateOnly DateOfBirth { get; set; }

    [MaxLength(20, ErrorMessage = "Gender cannot exceed 20 characters.")]
    public string? Gender { get; set; }

    [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? PhoneNumber { get; set; }

    [MaxLength(10, ErrorMessage = "Blood group cannot exceed 10 characters.")]
    public string? BloodGroup { get; set; }

    [MaxLength(20, ErrorMessage = "Emergency contact cannot exceed 20 characters.")]
    public string? EmergencyContact { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    public AddressRequestDto Address { get; set; } = new();
}

public class UpdatePatientRequestDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Gender cannot exceed 20 characters.")]
    public string? Gender { get; set; }

    [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? PhoneNumber { get; set; }

    [MaxLength(10, ErrorMessage = "Blood group cannot exceed 10 characters.")]
    public string? BloodGroup { get; set; }

    [MaxLength(20, ErrorMessage = "Emergency contact cannot exceed 20 characters.")]
    public string? EmergencyContact { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    public AddressRequestDto Address { get; set; } = new();
}

public class PatientResponseDto
{
    public int PatientId { get; set; }
    public string MRN { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? BloodGroup { get; set; }
    public string? EmergencyContact { get; set; }
    public AddressResponseDto Address { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class PatientSummaryDto
{
    public int PatientId { get; set; }
    public string MRN { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
}
