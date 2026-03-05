using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreatePatientAllergyRequestDto
{
    [Required(ErrorMessage = "PatientId is required.")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Allergen name is required.")]
    [MaxLength(100, ErrorMessage = "Allergen name cannot exceed 100 characters.")]
    public string AllergenName { get; set; } = string.Empty;

    [MaxLength(50, ErrorMessage = "Severity cannot exceed 50 characters.")]
    public string? Severity { get; set; }

    [MaxLength(200, ErrorMessage = "Reaction cannot exceed 200 characters.")]
    public string? Reaction { get; set; }
}

public class PatientAllergyResponseDto
{
    public int AllergyId { get; set; }
    public int PatientId { get; set; }
    public string AllergenName { get; set; } = string.Empty;
    public string? Severity { get; set; }
    public string? Reaction { get; set; }
    public DateTime RecordedAt { get; set; }
}
