using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateDoctorScheduleRequestDto
{
    [Required(ErrorMessage = "DoctorId is required.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Day of week is required.")]
    [Range(0, 6, ErrorMessage = "Day of week must be between 0 (Sunday) and 6 (Saturday).")]
    public int DayOfWeek { get; set; }

    [Required(ErrorMessage = "Start time is required.")]
    public TimeOnly StartTime { get; set; }

    [Required(ErrorMessage = "End time is required.")]
    public TimeOnly EndTime { get; set; }

    [Range(5, 120, ErrorMessage = "Slot duration must be between 5 and 120 minutes.")]
    public int SlotDurationMinutes { get; set; } = 15;
}

public class DoctorScheduleResponseDto
{
    public int ScheduleId { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public int DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotDurationMinutes { get; set; }
    public bool IsActive { get; set; }
}
