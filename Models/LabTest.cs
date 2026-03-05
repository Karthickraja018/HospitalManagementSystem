using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class LabTest
{
    public int LabTestId { get; set; }

    [Required]
    [MaxLength(150)]
    public string TestName { get; set; } = string.Empty;

    public ICollection<OrderedTest> OrderedTests { get; set; } = [];
}
