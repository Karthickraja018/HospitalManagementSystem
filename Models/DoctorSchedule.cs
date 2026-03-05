namespace HospitalManagementSystem.Models;

public class DoctorSchedule
{
    public int ScheduleId { get; set; }

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int SlotDurationMinutes { get; set; } = 15;

    public bool IsActive { get; set; } = true;
}
