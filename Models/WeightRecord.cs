using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class WeightRecord
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    [Range(1, 500)]
    public decimal WeightKg { get; set; }

    [Range(50, 250)]
    public decimal HeightCm { get; set; }

    public decimal BMI =>
        Math.Round(
            WeightKg / (HeightCm / 100m * (HeightCm / 100m)),
            2);

    public string? Notes { get; set; }
}