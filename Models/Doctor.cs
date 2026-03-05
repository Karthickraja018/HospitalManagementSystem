using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Doctor
{
    public int DoctorId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Qualification { get; set; }

    [Range(0, int.MaxValue)]
    public int? ExperienceYears { get; set; }

    public int? AddressId { get; set; }
    public Address? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DoctorDepartment> DoctorDepartments { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = [];
}
