using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Medicine
{
    public int MedicineId { get; set; }

    [Required]
    [MaxLength(150)]
    public string MedicineName { get; set; } = string.Empty;

    public ICollection<Prescription> Prescriptions { get; set; } = [];
}
