using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOs;

public class CreateOrderedTestRequestDto
{
    [Required(ErrorMessage = "ConsultationId is required.")]
    public int ConsultationId { get; set; }

    [Required(ErrorMessage = "LabTestId is required.")]
    public int LabTestId { get; set; }
}

public class UpdateOrderedTestRequestDto
{
    [Required(ErrorMessage = "Status is required.")]
    [MaxLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
    public string Status { get; set; } = string.Empty;

    public string? Result { get; set; }

    public DateTime? ResultDate { get; set; }
}

public class OrderedTestResponseDto
{
    public int OrderedTestId { get; set; }
    public int ConsultationId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Result { get; set; }
    public DateTime? ResultDate { get; set; }
}
