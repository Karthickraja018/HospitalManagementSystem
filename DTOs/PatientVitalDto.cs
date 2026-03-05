using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreatePatientVitalRequestDto
{
    [Required(ErrorMessage = "PatientId is required.")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "ConsultationId is required.")]
    public int ConsultationId { get; set; }

    [Range(30.0, 45.0, ErrorMessage = "Temperature must be between 30.0°C and 45.0°C.")]
    public decimal? Temperature_C { get; set; }

    [Range(50, 250, ErrorMessage = "Systolic BP must be between 50 and 250 mmHg.")]
    public int? SystolicBP { get; set; }

    [Range(30, 150, ErrorMessage = "Diastolic BP must be between 30 and 150 mmHg.")]
    public int? DiastolicBP { get; set; }

    [Range(30, 250, ErrorMessage = "Heart rate must be between 30 and 250 BPM.")]
    public int? HeartRate_BPM { get; set; }

    [Range(0, 100, ErrorMessage = "SpO2 must be between 0% and 100%.")]
    public int? SpO2_Percentage { get; set; }

    [Range(0.01, 500.0, ErrorMessage = "Weight must be between 0.01 and 500 KG.")]
    public decimal? Weight_KG { get; set; }
}

public class PatientVitalResponseDto
{
    public int VitalId { get; set; }
    public int PatientId { get; set; }
    public int ConsultationId { get; set; }
    public decimal? Temperature_C { get; set; }
    public int? SystolicBP { get; set; }
    public int? DiastolicBP { get; set; }
    public int? HeartRate_BPM { get; set; }
    public int? SpO2_Percentage { get; set; }
    public decimal? Weight_KG { get; set; }
    public DateTime RecordedAt { get; set; }
}
