using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class AppointmentStatus
{
    public int StatusId { get; set; }

    [Required]
    [MaxLength(50)]
    public string StatusName { get; set; } = string.Empty;

    public ICollection<Appointment> Appointments { get; set; } = [];
}
