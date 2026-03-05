using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateConsultationRequestDto
{
    [Required(ErrorMessage = "AppointmentId is required.")]
    public int AppointmentId { get; set; }

    public int? ICDId { get; set; }

    [MaxLength(1000, ErrorMessage = "Chief complaint cannot exceed 1000 characters.")]
    public string? ChiefComplaint { get; set; }

    [MaxLength(1000, ErrorMessage = "Examination notes cannot exceed 1000 characters.")]
    public string? Examination { get; set; }

    [MaxLength(500, ErrorMessage = "Diagnosis notes cannot exceed 500 characters.")]
    public string? DiagnosisNotes { get; set; }

    [MaxLength(1000, ErrorMessage = "Treatment plan cannot exceed 1000 characters.")]
    public string? TreatmentPlan { get; set; }

    public string? Notes { get; set; }
}

public class UpdateConsultationRequestDto
{
    public int? ICDId { get; set; }

    [MaxLength(1000, ErrorMessage = "Chief complaint cannot exceed 1000 characters.")]
    public string? ChiefComplaint { get; set; }

    [MaxLength(1000, ErrorMessage = "Examination notes cannot exceed 1000 characters.")]
    public string? Examination { get; set; }

    [MaxLength(500, ErrorMessage = "Diagnosis notes cannot exceed 500 characters.")]
    public string? DiagnosisNotes { get; set; }

    [MaxLength(1000, ErrorMessage = "Treatment plan cannot exceed 1000 characters.")]
    public string? TreatmentPlan { get; set; }

    public string? Notes { get; set; }
}

public class ConsultationResponseDto
{
    public int ConsultationId { get; set; }
    public int AppointmentId { get; set; }
    public string? ICDCode { get; set; }
    public string? ICDDescription { get; set; }
    public string? ChiefComplaint { get; set; }
    public string? Examination { get; set; }
    public string? DiagnosisNotes { get; set; }
    public string? TreatmentPlan { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<PatientVitalResponseDto> Vitals { get; set; } = [];
    public IEnumerable<PrescriptionResponseDto> Prescriptions { get; set; } = [];
    public IEnumerable<OrderedTestResponseDto> OrderedTests { get; set; } = [];
}
