using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Prescription
{
    public int PrescriptionId { get; set; }

    public int ConsultationId { get; set; }
    public Consultation Consultation { get; set; } = null!;

    public int MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;

    [MaxLength(50)]
    public string? Dosage { get; set; }

    [MaxLength(50)]
    public string? Frequency { get; set; }

    [MaxLength(50)]
    public string? Route { get; set; }

    [Range(1, int.MaxValue)]
    public int? DurationDays { get; set; }

    [MaxLength(200)]
    public string? Instructions { get; set; }
}
