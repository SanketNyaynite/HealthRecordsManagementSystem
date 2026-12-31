using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class HealthProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(30)]
    public string? SexAtBirth { get; set; }

    [Range(50, 250)]
    public decimal? HeightCm { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}