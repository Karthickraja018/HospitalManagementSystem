using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateAppointmentRequestDto
{
    [Required(ErrorMessage = "PatientId is required.")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "DoctorId is required.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "StatusId is required.")]
    public int StatusId { get; set; }

    [Required(ErrorMessage = "Appointment start time is required.")]
    public DateTime AppointmentStart { get; set; }

    [Required(ErrorMessage = "Appointment end time is required.")]
    public DateTime AppointmentEnd { get; set; }

    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters.")]
    public string? Reason { get; set; }
}

public class UpdateAppointmentRequestDto
{
    [Required(ErrorMessage = "StatusId is required.")]
    public int StatusId { get; set; }

    [Required(ErrorMessage = "Appointment start time is required.")]
    public DateTime AppointmentStart { get; set; }

    [Required(ErrorMessage = "Appointment end time is required.")]
    public DateTime AppointmentEnd { get; set; }

    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters.")]
    public string? Reason { get; set; }
}

public class AppointmentResponseDto
{
    public int AppointmentId { get; set; }
    public PatientSummaryDto Patient { get; set; } = new();
    public DoctorSummaryDto Doctor { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public DateTime AppointmentStart { get; set; }
    public DateTime AppointmentEnd { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}
