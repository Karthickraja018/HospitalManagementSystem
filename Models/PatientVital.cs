using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class PatientVital
{
    public int VitalId { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int ConsultationId { get; set; }
    public Consultation Consultation { get; set; } = null!;

    [Range(30.0, 45.0)]
    public decimal? Temperature_C { get; set; }

    [Range(50, 250)]
    public int? SystolicBP { get; set; }

    [Range(30, 150)]
    public int? DiastolicBP { get; set; }

    [Range(30, 250)]
    public int? HeartRate_BPM { get; set; }

    [Range(0, 100)]
    public int? SpO2_Percentage { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal? Weight_KG { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
