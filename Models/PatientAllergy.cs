using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class PatientAllergy
{
    public int AllergyId { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string AllergenName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Severity { get; set; }

    [MaxLength(200)]
    public string? Reaction { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
