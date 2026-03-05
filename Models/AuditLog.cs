using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models;

public class AuditLog
{
    public int AuditId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(100)]
    public string? Action { get; set; }

    [MaxLength(100)]
    public string? EntityName { get; set; }

    public int? EntityId { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
