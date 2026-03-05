using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class ICDCode
{
    public int ICDId { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public ICollection<Consultation> Consultations { get; set; } = [];
}
