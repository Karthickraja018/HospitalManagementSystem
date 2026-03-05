using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Patient
{
    public int PatientId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string MRN { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(10)]
    public string? BloodGroup { get; set; }

    [MaxLength(20)]
    public string? EmergencyContact { get; set; }

    public int AddressId { get; set; }
    public Address Address { get; set; } = null!;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PatientAllergy> PatientAllergies { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<PatientVital> PatientVitals { get; set; } = [];
}
