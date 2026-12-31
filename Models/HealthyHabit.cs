using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class HealthyHabit
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string HabitName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Unit { get; set; }

    public decimal DailyGoal { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}