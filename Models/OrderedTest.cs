using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class OrderedTest
{
    public int OrderedTestId { get; set; }

    public int ConsultationId { get; set; }
    public Consultation Consultation { get; set; } = null!;

    public int LabTestId { get; set; }
    public LabTest LabTest { get; set; } = null!;

    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    public string? Result { get; set; }

    public DateTime? ResultDate { get; set; }
}
