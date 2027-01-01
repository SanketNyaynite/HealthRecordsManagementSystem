
using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class MedicalDocument
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Category { get; set; }

    [MaxLength(150)]
    public string? Provider { get; set; }

    public DateTime DocumentDate { get; set; }

    [MaxLength(80)]
    public string? VisitType { get; set; }

    [Range(0, 1000000)]
    public decimal? VisitCost { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required, MaxLength(255)]
    public string StoredFileName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
