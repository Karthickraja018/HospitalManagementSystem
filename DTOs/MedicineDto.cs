using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateMedicineRequestDto
{
    [Required(ErrorMessage = "Medicine name is required.")]
    [MaxLength(150, ErrorMessage = "Medicine name cannot exceed 150 characters.")]
    public string MedicineName { get; set; } = string.Empty;
}

public class MedicineResponseDto
{
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
}
