using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class AuditLog
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? EntityName { get; set; }

    public int? EntityId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}