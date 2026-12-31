using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class LabResult
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string TestName { get; set; } = string.Empty;

    public DateTime TestDate { get; set; }

    public decimal ResultValue { get; set; }

    [Required, MaxLength(30)]
    public string Unit { get; set; } = string.Empty;

    public decimal? ReferenceMin { get; set; }

    public decimal? ReferenceMax { get; set; }

    [MaxLength(150)]
    public string? Provider { get; set; }

    public int? MedicalDocumentId { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}