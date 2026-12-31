using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class MedicalNote
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public DateTime NoteDate { get; set; }

    [MaxLength(80)]
    public string? Category { get; set; }

    [MaxLength(150)]
    public string? Provider { get; set; }

    public string? Observations { get; set; }

    public string? Diagnosis { get; set; }

    public string? TreatmentPlan { get; set; }

    public string? FollowUpInstructions { get; set; }

    public string? AdditionalComments { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}