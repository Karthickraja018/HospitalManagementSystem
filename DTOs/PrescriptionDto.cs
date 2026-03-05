using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreatePrescriptionRequestDto
{
    [Required(ErrorMessage = "ConsultationId is required.")]
    public int ConsultationId { get; set; }

    [Required(ErrorMessage = "MedicineId is required.")]
    public int MedicineId { get; set; }

    [MaxLength(50, ErrorMessage = "Dosage cannot exceed 50 characters.")]
    public string? Dosage { get; set; }

    [MaxLength(50, ErrorMessage = "Frequency cannot exceed 50 characters.")]
    public string? Frequency { get; set; }

    [MaxLength(50, ErrorMessage = "Route cannot exceed 50 characters.")]
    public string? Route { get; set; }

    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
    public int? DurationDays { get; set; }

    [MaxLength(200, ErrorMessage = "Instructions cannot exceed 200 characters.")]
    public string? Instructions { get; set; }
}

public class PrescriptionResponseDto
{
    public int PrescriptionId { get; set; }
    public int ConsultationId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string? Dosage { get; set; }
    public string? Frequency { get; set; }
    public string? Route { get; set; }
    public int? DurationDays { get; set; }
    public string? Instructions { get; set; }
}
