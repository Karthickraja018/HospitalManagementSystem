using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Consultation
{
    public int ConsultationId { get; set; }

    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;

    public int? ICDId { get; set; }
    public ICDCode? ICDCode { get; set; }

    [MaxLength(1000)]
    public string? ChiefComplaint { get; set; }

    [MaxLength(1000)]
    public string? Examination { get; set; }

    [MaxLength(500)]
    public string? DiagnosisNotes { get; set; }

    [MaxLength(1000)]
    public string? TreatmentPlan { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PatientVital> PatientVitals { get; set; } = [];
    public ICollection<Prescription> Prescriptions { get; set; } = [];
    public ICollection<OrderedTest> OrderedTests { get; set; } = [];
}
