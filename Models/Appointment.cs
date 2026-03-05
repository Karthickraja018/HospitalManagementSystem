using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Appointment
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public int StatusId { get; set; }
    public AppointmentStatus Status { get; set; } = null!;

    [Required]
    public DateTime AppointmentStart { get; set; }

    [Required]
    public DateTime AppointmentEnd { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Consultation? Consultation { get; set; }
}
