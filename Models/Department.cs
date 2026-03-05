using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class Department
{
    public int DepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;

    public ICollection<DoctorDepartment> DoctorDepartments { get; set; } = [];
}
